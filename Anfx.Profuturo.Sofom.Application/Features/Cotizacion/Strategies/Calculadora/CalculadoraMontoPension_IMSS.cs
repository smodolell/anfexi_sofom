using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 2. MontoPensionSueldo  IMSS
public class CalculadoraMontoPension_IMSS : CalculadoraStrategyBase
{
    public CalculadoraMontoPension_IMSS(IPlanRepository planRepository, IContratoRepository contratoRepository, ICatalogoRepository catalogoRepository, ICalculoHelper calculoHelper) : base(planRepository, contratoRepository, catalogoRepository, calculoHelper)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return (
            CotizadorConstants.TipoCotizacion.EsMontoPension(context.TipoCotizacion) &&
            context.EsIMSS
        );
    }

    public async override Task<CotizadorOpcionDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);
        if (context.Plan == null || context.Plazo == null || context.Periodicidad == null)
        {
            throw new Exception("Datos de plan, plazo o periodicidad no encontrados.");
        }
        // Convertir a mensual
        decimal montoMensual = context.MontoPrestamo / (context.Periodicidad.NoPagosMes ?? 1);

        // Calcular descuento máximo permitido
        decimal descuentoMaximo = _calculoHelper.CalcularDescuentoMaximoPermitido(
            montoMensual,
            context.Plan.MontoMinimoPension,
            context.Plan.porcentajeDescuento ?? 0,
            context.Periodicidad.NoPagosMes);

        // Calcular tasa periódica
        double tasaPeriodica = _calculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        // Calcular monto del préstamo
        decimal montoPrestamo = _calculoHelper.CalcularValorPresente(
            descuentoMaximo,
            (decimal)tasaPeriodica,
            context.Plazo.Plazo);

        // Ajustar por pensión alimenticia si aplica
        if (context.MontoOrfandad > 0)
        {
            decimal ajustePension = context.MontoOrfandad * (context.PorcentajePencion / 100);
            descuentoMaximo = Math.Max(descuentoMaximo - ajustePension, 0);
        }

        return ConstruirOpcionBase(context, montoPrestamo, descuentoMaximo);

    }
}
