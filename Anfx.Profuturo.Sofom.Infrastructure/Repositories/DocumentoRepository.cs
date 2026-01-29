using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class DocumentoRepository(ApplicationDbContext dbContext) : IDocumentoRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public string GetNombreDocumento(int idTipoDocumento)
    {
        try
        {
            if (idTipoDocumento == 999)
            {
                return "DocumentoCompletoIMSS";
            }

            if (idTipoDocumento == 9999)
            {
                return "DocumentoCompletoPensiones";
            }

            var nombre = _dbContext.OT_TipoDocImprimir.FirstOrDefault(r => r.IdTipoDocImprimir == idTipoDocumento);
            if (nombre != null)
            {
                return nombre.NombreArchivo;
            }

            return "";
        }
        catch (Exception e)
        {
            return "Sin Nombre";
        }
    }
}
