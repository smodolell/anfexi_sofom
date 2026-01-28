namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

public interface IFolioService
{
    Task<string> GenerarFolioAsync(int idCotizador, int idAgencia);
    
}


