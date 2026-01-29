using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;

namespace Anfx.Profuturo.Sofom.Infrastructure.Services;

internal class FaseService(ApplicationDbContext dbContext) : IFaseService
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public List<FaseItem> ObtenerFaltantes(string folio)
    {
        try
        {
            var cot_cotiza = _dbContext.COT_Cotizador.Any(a => a.Folio == folio) ? _dbContext.COT_Cotizador.FirstOrDefault(f => f.Folio == folio) : new COT_Cotizador() { IdCotizador = 0 };
            var ot_sol = _dbContext.OT_Solicitud.Any(a => a.IdCotizador == cot_cotiza.IdCotizador) ? _dbContext.OT_Solicitud.FirstOrDefault(s => s.IdCotizador == cot_cotiza.IdCotizador) : new OT_Solicitud() { };
            if (_dbContext.OT_FaseHistoria.Where(w => w.IdSolicitud == ot_sol.IdSolicitud).Count() > 0)
            {
                var ot_sfh = _dbContext.OT_FaseHistoria
                    .Where(w => w.IdSolicitud == ot_sol.IdSolicitud)
                    .OrderByDescending(o => o.IdFaseHistoria)
                    .ToList();

                var ot_f = _dbContext.OT_Fase.ToList();
                var historiaF = ot_sfh
                    .OrderByDescending(x => x.FechaUltimaModificacion)
                    .AsEnumerable()
                    .GroupBy(s =>
                        ot_f.Any(r => r.IdFase == s.IdFase)
                            ? ot_f.First(r => r.IdFase == s.IdFase).NombreFase
                            : "Fase desconocida"
                    )
                    .Select(g => g.First())
                    .Select(s => new FaseItem
                    {
                        Fase = ot_f.Any(r => r.IdFase == s.IdFase)
                            ? ot_f.First(r => r.IdFase == s.IdFase).NombreFase
                            : "Fase desconocida",
                        EstadoFase = _dbContext.OT_EstatusFase
                            .Where(a => a.IdEstatusFase == s.IdEstatusFase)
                            .Select(a => a.Titulo)
                            .FirstOrDefault() ?? "",
                        fechaOperacion = s.FechaUltimaModificacion.ToString() ?? "",
                        comentario = s.Comentario ?? ""
                    }).ToList();

                return historiaF;
            }
            else
            {
                var reestructura = _dbContext.RC_Reestructuracion.Where(s => s.IdSolicitudNew == ot_sol.IdSolicitud);
                var ot_solFaseHist = reestructura.First().RC_ProcesoHistorial.OrderByDescending(w => w.IdProcesoHistorial);
                var unaOt_solFaseHist = ot_solFaseHist.First();
                var proceso = _dbContext.RC_Proceso.Select(s => s);
                var fase = _dbContext.RC_Proceso.FirstOrDefault(w => w.IdProceso == unaOt_solFaseHist.IdProceso);
                var historiaFases = ot_solFaseHist
                    .OrderByDescending(x => x.FechaUltimaModificacion)
                    .GroupBy(s => proceso.FirstOrDefault(r => r.IdProceso == s.IdProceso)?.NombreProceso)
                    .Select(g => g.First())
                    .Select(s => new FaseItem
                    {
                        Fase = proceso.Any(a => a.IdProceso == s.IdProceso) ? proceso.First(r => r.IdProceso == s.IdProceso).NombreProceso : "",
                        EstadoFase = _dbContext.RC_ProcesoEstado.Any(a => a.IdEstadoProceso == s.IdEstadoProceso) ? _dbContext.RC_ProcesoEstado.First(f => f.IdEstadoProceso == s.IdEstadoProceso).EstadoProceso : ""
                    }).ToList();

                return historiaFases;
            }
        }
        catch (Exception e)
        {
            return null;
        }
    }
}
