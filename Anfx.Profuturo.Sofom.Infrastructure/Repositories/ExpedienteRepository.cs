using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

public class ExpedienteRepository(ApplicationDbContext dbContext,IConsecutivoService consecutivoService) : IExpedienteRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IConsecutivoService _consecutivoService = consecutivoService;

    public async Task AddAsync(EXP_Expediente expediente, CancellationToken cancellationToken = default)
    {
        await _dbContext.EXP_Expediente.AddAsync(expediente);
    }

    public Task<int> AddDocumentosAsync(List<EXP_ExpedienteDocumento> documentos)
    {
        throw new NotImplementedException();
    }

    public async Task CreateExpedienteBySolicitanteId(int idSolicitante, int tipoPersona)
    {
        var itemDb = _dbContext.EXP_Expediente.FirstOrDefault(f =>
                f.IdDuenioExpediente == idSolicitante &&
                f.IdQuePersona == tipoPersona);

        if (itemDb == null)
        {
            var idExpediente = await _consecutivoService.ObtenerSiguienteConsecutivoAsync("EXP_Expediente");

            itemDb = new EXP_Expediente
            {
                IdExpediente = idExpediente.ConsecutivoGenerado,
                IdDuenioExpediente = idSolicitante,
                IdQuePersona = tipoPersona
            };

            await _dbContext.EXP_Expediente.AddAsync(itemDb);
        }

        var oSolicitud = _dbContext.OT_Solicitud.FirstOrDefault(s => s.IdSolicitante == idSolicitante);
        var c_cotizador = _dbContext.COT_Cotizador.Where(w => w.IdCotizador == oSolicitud.IdCotizador);
        var idAgencia = c_cotizador.Any() ? c_cotizador.First().IdAgencia : 0;
        var idUsuario = oSolicitud.IdAsesor;

        var documentosFaltantes = _dbContext.EXP_ExpedienteDocumento
                .FromSqlRaw(@"
								SELECT
									CAST((ROW_NUMBER() OVER (ORDER BY ee.IdExpediente)) AS INT) AS IdExpedienteDocumento, 
									ee.IdExpediente,
									edc.IdDocumentoConfig,
									CAST({0} AS INT) AS IdUsuario,
									eed.IdEstadoDocumento,
									CAST('' AS VARCHAR(100)) AS Comentario,
									GETDATE() AS 'FechaUltimaModificacion',
									NULL AS FechaVigencia
								FROM EXP_Expediente ee
								INNER JOIN EXP_QuePersona_TPA eqpt ON eqpt.IdQuePersona = ee.IdQuePersona
								INNER JOIN EXP_DocumentoConfig edc ON edc.IdTipoPersonaAplica = eqpt.IdTipoPersonaAplica AND edc.Activo = 1
								INNER JOIN EXP_Documento ed ON ed.IdDocumento = edc.IdDocumento
								INNER JOIN EXP_EstadoDocumento eed ON eed.PorDefecto = 1
								WHERE ee.IdExpediente = {1}
								AND NOT EXISTS(
									SELECT * FROM EXP_ExpedienteDocumento e 
									WHERE e.IdDocumentoConfig = edc.IdDocumentoConfig AND e.IdExpediente = {1} 
								) 
								AND ed.IdAgencia = {2}",
                    idUsuario, itemDb.IdExpediente, idAgencia)
                .ToList()
                .Select(s => new EXP_ExpedienteDocumento
                {
                    IdExpedienteDocumento = s.IdExpedienteDocumento,
                    IdExpediente = s.IdExpediente,
                    IdDocumentoConfig = s.IdDocumentoConfig,
                    IdUsuario = s.IdUsuario,
                    IdEstadoDocumento = s.IdEstadoDocumento,
                    Comentario = s.Comentario,
                    FechaUltimaModificacion = DateTime.Now,
                    FechaVigencia = null
                }).ToList();


        if (documentosFaltantes.Any())
        {
            var idConsecutivo = await _consecutivoService.ObtenerSiguienteConsecutivoAsync("EXP_ExpedienteDocumento");

            documentosFaltantes.ForEach(doc =>
            {
                doc.IdExpedienteDocumento = idConsecutivo.ConsecutivoGenerado++;
                itemDb.EXP_ExpedienteDocumento.Add(doc);
            });


            var idMax = itemDb.EXP_ExpedienteDocumento.Max(s => (int?)s.IdExpedienteDocumento);
            await _consecutivoService.ReiniciarConsecutivoAsync("EXP_ExpedienteDocumento", idMax??0);
        }

      



    }


}
