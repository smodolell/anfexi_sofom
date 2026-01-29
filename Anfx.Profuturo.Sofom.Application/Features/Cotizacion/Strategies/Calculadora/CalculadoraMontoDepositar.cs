using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 4. MontoDepositar
public class CalculadoraMontoDepositar : CalculadoraStrategyBase
{
    public CalculadoraMontoDepositar(IPlanRepository planRepository, IContratoRepository contratoRepository, ICatalogoRepository catalogoRepository, ICalculoHelper calculoHelper) : base(planRepository, contratoRepository, catalogoRepository, calculoHelper)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return CotizadorConstants.TipoCotizacion.EsMontoDepositar(context.TipoCotizacion) && !context.EsIMSS;
    }

    public override async Task<CotizadorOpcionDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);
        if (context.Plan == null || context.Plazo == null || context.Periodicidad == null)
        {
            throw new Exception("Datos de plan, plazo o periodicidad no encontrados.");
        }
        decimal montoBase = context.MontoPrestamo;

        // Ajustar por pensión si no hay pensión alimenticia
        if (context.MontoOrfandad < 1)
        {
            montoBase = montoBase * (context.PorcentajePencion / 100);
        }

        // Calcular descuento mensual
        decimal tasaDescuento = (decimal)_calculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        decimal descuentoMensual = _calculoHelper.CalcularPagoPeriodico(
            montoBase,
            tasaDescuento,
            context.Plazo.Plazo);

        // Ajustar por pensión alimenticia
        if (context.MontoOrfandad > 0)
        {
            decimal ajuste = context.MontoOrfandad * (context.PorcentajePencion / 100);
            descuentoMensual = Math.Max(descuentoMensual - ajuste, 0);
        }

        // Calcular monto final basado en descuento ajustado
        int numeroPagos = _calculoHelper.CalcularNumeroPagos(
            context.Plazo.Plazo,
            context.Periodicidad.NroPagosAnio);

        decimal montoPrestamo = _calculoHelper.CalcularSumaFlujosDescontados(
            descuentoMensual,
            tasaDescuento,
            numeroPagos);

        return ConstruirOpcionBase(context, montoPrestamo, descuentoMensual);

        
    }
}
