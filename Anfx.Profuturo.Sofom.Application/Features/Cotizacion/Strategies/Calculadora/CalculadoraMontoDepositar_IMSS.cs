using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 4. MontoDepositar
public class CalculadoraMontoDepositar_IMSS : CalculadoraStrategyBase
{
    public CalculadoraMontoDepositar_IMSS(IPlanRepository planRepository, IContratoRepository contratoRepository, ICatalogoRepository catalogoRepository, ICalculoHelper calculoHelper) : base(planRepository, contratoRepository, catalogoRepository, calculoHelper)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return CotizadorConstants.TipoCotizacion.EsMontoDepositar(context.TipoCotizacion) && context.EsIMSS;
    }
    public override async Task<CotizadorOpcionDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);
        if (context.Plan == null || context.Plazo == null || context.Periodicidad == null)
        {
            throw new Exception("Datos de plan, plazo o periodicidad no encontrados.");
        }
        // Para IMSS tipo 4, aplicar seguro piramidado si no es seguro incluido
        decimal montoBase = context.MontoPrestamo;

        if (context.IdTipoSeguro != 1) // No es seguro incluido
        {
            montoBase = _calculoHelper.CalcularSeguroPiramidado(
                context.MontoPrestamo,
                context.PorcentajeSeguro);
        }

        // Calcular descuento mensual
        double tasaPeriodica = _calculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        decimal descuentoMensual = _calculoHelper.CalcularPagoPeriodico(
            montoBase,
            (decimal)tasaPeriodica,
            context.Plazo.Plazo);

        // Ajustar por capacidad de pago
        if (context.CapacidadPagoInforme>0)
        {
            decimal capacidadDisponible = context.CapacidadPagoInforme;
            if (context.MontoOrfandad > 0)
            {
                capacidadDisponible -= context.MontoOrfandad * (context.PorcentajePencion / 100);
            }
            descuentoMensual = Math.Min(descuentoMensual, capacidadDisponible);
        }

        // Recalcular monto basado en el descuento ajustado
        decimal montoPrestamo = _calculoHelper.CalcularValorPresente(
            descuentoMensual,
            (decimal)tasaPeriodica,
            context.Plazo.Plazo);

        return ConstruirOpcionBase(context, montoPrestamo, descuentoMensual);
    }
}