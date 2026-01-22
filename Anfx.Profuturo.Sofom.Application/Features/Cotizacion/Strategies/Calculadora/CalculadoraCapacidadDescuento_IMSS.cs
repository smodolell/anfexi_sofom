using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

public class CalculadoraCapacidadDescuento_IMSS : CalculadoraStrategyBase
{
    public CalculadoraCapacidadDescuento_IMSS(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return (CotizadorConstants.TipoCotizacion.EsCapacidadDescuento(context.TipoCotizacion) && context.EsIMSS);
    }

    public override async Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context)
    {
        await this.LoadData(context);

        if (context.Plan == null || context.Plazo == null || context.Periodicidad == null)
        {
            throw new Exception("Datos de plan, plazo o periodicidad no encontrados.");
        }


        var opcion = new OpcionCotizadorDto();


        // Configurar contexto
        context.IngresosMensuales = (context.CapacidadPagoInforme * 100) / 30;
        context.MontoPrestamo = context.CapacidadPagoInforme;


        // Calcular tasas
        double tasaPeriodica = CalculoHelper.CalcularTasaPeriodica(
            context.InteresAnualIVA,
            context.Periodicidad.NroPagosAnio);

        decimal descuentoMensual = CalcularDescuentoMensual(context);

        // Calcular monto del préstamo
        decimal montoPrestamo = CalculoHelper.CalcularValorPresente(descuentoMensual, (decimal)tasaPeriodica, context.Plazo.Plazo);

        return new OpcionCotizadorDto
        {
            Plazo = context.Plazo.Plazo,
            MontoPrestamo = montoPrestamo,
            PorcentajeSeguro = context.PorcentajeSeguro,
            DescuentoMensual = descuentoMensual,
            Tasa = (decimal)tasaPeriodica,
        };
    }


    private decimal CalcularDescuentoMensual(CalculoContextDto context)
    {
        if (context.MontoOrfandad > 0)
        {
            // Caso con pensión alimenticia
            return CalculoHelper.CalcularDescuentoConPensionAlimenticia(
                context.CapacidadPagoInforme,
                context.MontoOrfandad,
                context.PorcentajePencion);
        }
        else
        {
            // Caso sin pensión alimenticia
            return context.CapacidadPagoInforme * (context.PorcentajePencion / 100);
        }
    }
}
