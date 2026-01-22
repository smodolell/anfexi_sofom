using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Factories;

public class CalculadoraStrategyFactory : ICalculadoraStrategyFactory
{
    private readonly IEnumerable<ICalculadoraStrategy> _calculadoras;

    public CalculadoraStrategyFactory(IEnumerable<ICalculadoraStrategy> calculadoras)
    {
        _calculadoras = calculadoras;
    }

    public ICalculadoraStrategy CrearCalculadora(CalculoContextDto context)
    {
        return _calculadoras.FirstOrDefault(c => c.AplicaPara(context))
            ?? throw new InvalidOperationException($"No hay calculadora para el contexto: {context.TipoCotizacion}");
    }
}
