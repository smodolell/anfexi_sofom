namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;

public interface ISolicitudService
{
    Task<Result<int>> CreateSolicitudAsync(int idCotizador);


}
