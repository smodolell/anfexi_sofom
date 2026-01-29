using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 2. MontoPensionSueldo 
public class CalculadoraMontoPension : CalculadoraStrategyBase
{
    public CalculadoraMontoPension(IPlanRepository planRepository, IContratoRepository contratoRepository, ICatalogoRepository catalogoRepository, ICalculoHelper calculoHelper) : base(planRepository, contratoRepository, catalogoRepository, calculoHelper)
    {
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

        // Lógica para otras agencias
        decimal montoMensual = context.MontoPrestamo / (context.Periodicidad.NoPagosMes ?? 1);

        // Calcular descuento
        decimal descuento = _calculoHelper.CalcularDescuentoMaximoPermitido(
            montoMensual,
            context.Plan.MontoMinimoPension,
            context.Plan.porcentajeDescuento ?? 0,
            context.Periodicidad.NoPagosMes);

        // Calcular tasa de descuento
        decimal tasaDescuento = (decimal)_calculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        int numeroPagos = _calculoHelper.CalcularNumeroPagos(
            context.Plazo.Plazo,
            context.Periodicidad.NroPagosAnio);

        // Calcular monto usando suma de flujos descontados
        decimal montoPrestamo = _calculoHelper.CalcularSumaFlujosDescontados(
            descuento,
            tasaDescuento,
            numeroPagos);

        // Ajustar por pensión
        if (context.MontoOrfandad < 1)
        {
            montoPrestamo = montoPrestamo * (context.PorcentajePencion / 100);
        }

        return ConstruirOpcionBase(context, montoPrestamo, descuento);
    }
}
