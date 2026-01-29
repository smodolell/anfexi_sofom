using Anfx.Profuturo.Sofom.Application.Common.Models;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;

public interface IServicioBase
{
    ErrorModel ConsultaError(CatalogoError error);
    ErrorModel ConsultaError(CatalogoError error, string subCodigo);
    List<ErrorModel> ConsultaErrores(CatalogoError error);
    List<ErrorModel> ConsultaErrores(CatalogoError error, string subCodigo);
    int ConsultaPlanAgencia(int idAgencia);
    //ModelCatTipoDocumentoExpediente ConsultaTipoDocumento(int idTipoDocumento, string folio);
    //ModelCatTiposMimeDocumento ConsultaTipoMIME(string TipoMIME);
}