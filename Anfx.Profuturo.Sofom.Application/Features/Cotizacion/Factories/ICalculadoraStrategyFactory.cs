using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Factories;

public interface ICalculadoraStrategyFactory
{
    ICalculadoraStrategy CrearCalculadora(CalculoContextDto context);
}
