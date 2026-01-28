namespace Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Services;

public interface ISolicitudService
{
    Task<Result<int>> CreateSolicitudAsync(int idCotizador);


}
