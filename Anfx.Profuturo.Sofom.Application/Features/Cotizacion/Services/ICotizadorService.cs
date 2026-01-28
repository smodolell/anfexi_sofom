using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

public interface ICotizadorService
{

    Task<Result<int>> CreateCotizadorAsync(CotizadorOpcionDto dto);

    Task<Result> CalcularCAT(int idCotizador);
}
