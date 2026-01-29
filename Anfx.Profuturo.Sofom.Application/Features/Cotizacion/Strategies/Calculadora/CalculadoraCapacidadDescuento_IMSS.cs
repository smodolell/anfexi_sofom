using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

public class CalculadoraCapacidadDescuento_IMSS : CalculadoraStrategyBase
{
    public CalculadoraCapacidadDescuento_IMSS(IPlanRepository planRepository, IContratoRepository contratoRepository, ICatalogoRepository catalogoRepository, ICalculoHelper calculoHelper) : base(planRepository, contratoRepository, catalogoRepository, calculoHelper)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return (CotizadorConstants.TipoCotizacion.EsCapacidadDescuento(context.TipoCotizacion) && context.EsIMSS);
    }


    public override async Task<CotizadorOpcionDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);

        if (context.Plan == null || context.Plazo == null || context.Periodicidad == null)
        {
            throw new Exception("Datos de plan, plazo o periodicidad no encontrados.");
        }

        // Configurar contexto específico para tipo 1
        context.IngresosMensuales = (context.CapacidadPagoInforme * 100) / 30;
        context.MontoPrestamo = context.CapacidadPagoInforme;

        double tasaPeriodica = _calculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        decimal descuentoMensual;
        if (context.MontoOrfandad > 0)
        {
            descuentoMensual = _calculoHelper.CalcularDescuentoConPensionAlimenticia(
                context.CapacidadPagoInforme,
                context.MontoOrfandad,
                context.PorcentajePencion);
        }
        else
        {
            descuentoMensual = context.CapacidadPagoInforme * (context.PorcentajePencion / 100);
        }

        // Limitar el descuento mensual al monto disponible
        descuentoMensual = Math.Min(descuentoMensual, context.MontoPrestamo);

        // Calcular monto del préstamo
        decimal montoPrestamo = _calculoHelper.CalcularValorPresente(
            descuentoMensual,
            (decimal)tasaPeriodica,
            context.Plazo.Plazo);

        // Aplicar límites del plan
        montoPrestamo = _calculoHelper.AplicarLimitesMonto(
            montoPrestamo,
            context.Plan.ImporteMinimo,
            context.Plan.ImporteMaximo);

        return ConstruirOpcionBase(context, montoPrestamo, descuentoMensual);
    }
}
