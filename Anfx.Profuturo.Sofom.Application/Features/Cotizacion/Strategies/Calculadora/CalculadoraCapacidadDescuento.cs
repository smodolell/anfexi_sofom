using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 1. CapacidadDescuento
public class CalculadoraCapacidadDescuento : CalculadoraStrategyBase
{
    private readonly ILogger<CalculadoraCapacidadDescuento> _logger;

    public CalculadoraCapacidadDescuento(
        IPlanRepository planRepository,
        IContratoRepository contratoRepository,
        ICatalogoRepository catalogoRepository,
        ICalculoHelper calculoHelper,
        ILogger<CalculadoraCapacidadDescuento> logger
    ) : base(planRepository, contratoRepository, catalogoRepository, calculoHelper)
    {
        _logger = logger;
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return (CotizadorConstants.TipoCotizacion.EsCapacidadDescuento(context.TipoCotizacion) && !context.EsIMSS);
    }

    public override async Task<CotizadorOpcionDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);

        if (context.Plan == null || context.Plazo == null || context.Periodicidad == null)
        {
            throw new Exception("Datos de plan, plazo o periodicidad no encontrados.");
        }

        // Fórmula para otras agencias (diferente a IMSS)
        decimal montoBase = context.MontoOrfandad > 0
            ? context.MontoPrestamo - (context.MontoOrfandad * (context.PorcentajePencion / 100))
            : context.MontoPrestamo;

        // Calcular suma de flujos descontados
        decimal tasaDescuento = (decimal)_calculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        int numeroPagos = _calculoHelper.CalcularNumeroPagos(
            context.Plazo.Plazo,
            context.Periodicidad.NroPagosAnio);

        decimal montoPrestamo = _calculoHelper.CalcularSumaFlujosDescontados(
            montoBase,
            tasaDescuento,
            numeroPagos);

        // Ajustar por porcentaje de pensión
        if (context.MontoOrfandad < 1)
        {
            montoPrestamo = montoPrestamo * (context.PorcentajePencion / 100);
        }

        // Calcular descuento mensual para otras agencias
        decimal descuentoMensual = _calculoHelper.CalcularPagoPeriodico(
            montoPrestamo,
            tasaDescuento,
            context.Plazo.Plazo);

        return ConstruirOpcionBase(context, montoPrestamo, descuentoMensual);
    }
}
