namespace Anfx.Profuturo.Sofom.Application.Features.Documentos.Services;

public interface  IDocumentoService
{
    Task<MemoryStream> GenerarPdfCompleto(int idSolicitud);
    Task<MemoryStream> GenerarPdfCompletoPensiones(int idSolicitud);
    Task<MemoryStream> CrearPdfDocContractuales(int idSolicitud, string NombreArchivo);
}
