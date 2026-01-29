using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 3. MontoPrestamo
public class CalculadoraMontoPrestamo_IMSS : CalculadoraStrategyBase
{
    public CalculadoraMontoPrestamo_IMSS(IPlanRepository planRepository, IContratoRepository contratoRepository, ICatalogoRepository catalogoRepository, ICalculoHelper calculoHelper) : base(planRepository, contratoRepository, catalogoRepository, calculoHelper)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return (
            CotizadorConstants.TipoCotizacion.EsMontoPrestamo(context.TipoCotizacion)
            && context.EsIMSS
            );
    }

    public override async Task<CotizadorOpcionDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);
        if (context.Plan == null || context.Plazo == null || context.Periodicidad == null)
        {
            throw new Exception("Datos de plan, plazo o periodicidad no encontrados.");
        }
        // Para IMSS, el monto ya viene dado
        decimal montoPrestamo = context.MontoPrestamo;

        // Calcular descuento mensual
        double tasaPeriodica = _calculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        decimal descuentoMensual = _calculoHelper.CalcularPagoPeriodico(
            montoPrestamo,
            (decimal)tasaPeriodica,
            context.Plazo.Plazo);

        // Ajustar por capacidad de pago
        if (context.CapacidadPagoInforme > 0)
        {
            descuentoMensual = Math.Min(descuentoMensual, context.CapacidadPagoInforme);
        }

        return ConstruirOpcionBase(context, montoPrestamo, descuentoMensual);
    }
}

