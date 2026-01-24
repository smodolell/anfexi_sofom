using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Factories;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Coordinators;

public class CotizacionCoordinator
{
    private readonly ICalculadoraStrategyFactory _calculadoraFactory;
    private readonly IEnumerable<ISeguroStrategy> _seguroStrategies;
    private readonly ITablaAmortizacionService _tablaAmortizacionService;

    public CotizacionCoordinator(
        ICalculadoraStrategyFactory calculadoraFactory,
        IEnumerable<ISeguroStrategy> seguroStrategies,
        ITablaAmortizacionService tablaAmortizacionService)
    {
        _calculadoraFactory = calculadoraFactory;
        _seguroStrategies = seguroStrategies;
        _tablaAmortizacionService = tablaAmortizacionService;
    }

    public async Task<OpcionCotizadorDto> CalcularOpcion(CalculoContextDto context)
    {
        // 1. Obtener calculadora principal
        var calculadora = _calculadoraFactory.CrearCalculadora(context);

        // 2. Calcular opción base
        var opcion = await calculadora.GetOpcion(context);

        // 3. Ajustar seguro según estrategia
        var seguroStrategy = _seguroStrategies.FirstOrDefault(s => s.AplicaPara(context.IdTipoSeguro));
        if (seguroStrategy != null)
        {
            opcion.Seguro = seguroStrategy.CalcularSeguro(
                opcion.MontoPrestamo,
                context.PorcentajeSeguro,
                context.SeguroGastosFunerarios);
            
        }
        opcion.idPlan = context.IdPlan;
        opcion.PrestamoMenosSeguro = opcion.MontoPrestamo - opcion.Seguro;
        opcion.MontoAproximadoDeposito = opcion.MontoPrestamo - opcion.Seguro;

        opcion.TablaAmortiza = await _tablaAmortizacionService.GenerarTablaAmortizacionAsync(
         context.IdPlan,
         context.IdPlazo,
         context.IdAgencia,
         context.IdPeriodicidad,
         opcion.MontoPrestamo);


        return opcion;
    }

   
}
