using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies;

public interface ICalculadoraStrategy
{
    Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context);

    bool AplicaPara(CalculoContextDto context);
}
