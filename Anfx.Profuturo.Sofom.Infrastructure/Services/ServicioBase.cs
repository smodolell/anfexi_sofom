using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Common.Models;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Anfx.Profuturo.Sofom.Infrastructure.Services;

public class ServicioBase : IServicioBase
{
    private readonly ApplicationDbContext db;

    public ServicioBase(ApplicationDbContext db)
    {
        this.db = db;
    }

    public ErrorModel ConsultaError(CatalogoError error)
    {
        return this.ConsultaError(error, string.Empty);
    }

    public ErrorModel ConsultaError(CatalogoError error, string subCodigo)
    {
        List<ErrorModel> lstErrores = this.ConsultaErrores(error, subCodigo);
        ErrorModel oError = new ErrorModel();
        if (lstErrores != null && lstErrores.Count > 0)
            oError = lstErrores[0];
        return oError;
    }

    public List<ErrorModel> ConsultaErrores(CatalogoError error)
    {
        return ConsultaErrores(error, string.Empty);
    }

    public List<ErrorModel> ConsultaErrores(CatalogoError error, string subCodigo)
    {
        var piCodigo = new SqlParameter("@piCodigo", SqlDbType.Int) { Value = (int)error };
        var pcSubCodigo = new SqlParameter("@pcSubCodigo", SqlDbType.VarChar, 50) { Value = subCodigo };

        var lstErrores = db.Database.SqlQueryRaw<ErrorModel>(
            "EXEC usp_SelCatErrores @piCodigo, @pcSubCodigo",
            piCodigo,
            pcSubCodigo
        ).ToList();

        return lstErrores;
    }


    public int ConsultaPlanAgencia(int idAgencia)
    {
        var test = (db.Database.SqlQuery<int>($"usp_SelAgenciaPlan @piIdAgencia = {idAgencia}")).ToList();
        return test[0];
    }

    //public ModelCatTipoDocumentoExpediente ConsultaTipoDocumento(int idTipoDocumento, string folio)
    //{
    //    var pTipoDocumento = new SqlParameter("@piTipoDocumento", idTipoDocumento);
    //    var pFolio = new SqlParameter("@Folio", folio);

    //    var lstTipoDocumento = db.Database.SqlQueryRaw<ModelCatTipoDocumentoExpediente>(
    //        "EXEC usp_SelCatTipoDocumentoExpediente @piTipoDocumento, @Folio",
    //         pTipoDocumento,
    //         pFolio
    //    ).ToList();

    //    return lstTipoDocumento.FirstOrDefault();
    //}

    //public ModelCatTiposMimeDocumento ConsultaTipoMIME(string TipoMIME)
    //{
    //    if (string.IsNullOrWhiteSpace(TipoMIME))
    //    {
    //        throw new ArgumentException("El parámetro TipoMIME no puede estar vacío.", nameof(TipoMIME));
    //    }

    //    List<ModelCatTiposMimeDocumento> lstTipoMIME = db.Database.SqlQueryRaw<ModelCatTiposMimeDocumento>("SELECT Id, Extencion, Descripcion, TipoMIME FROM CatTiposMimeDocumento WITH(NOLOCK) WHERE TipoMIME = {0}", TipoMIME).ToList();

    //    if (lstTipoMIME != null && lstTipoMIME.Count > 0)
    //    {
    //        return lstTipoMIME[0];
    //    }

    //    return null;
    //}
}