using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class SolicitudRepocitory(ApplicationDbContext dbContext) : ISolicitudRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public Task<OT_Solicitante?> GetSolicitanteByIdSolicitudAsync(int idSolicitud)
    {
        throw new NotImplementedException();
    }

    public async Task<OT_Solicitud?> GetSolicitudByCotizadorIdAsync(int idCotizador)
    {
        return await _dbContext.OT_Solicitud
            .Include(i => i.OT_FaseHistoria)
            .FirstOrDefaultAsync(s => s.IdCotizador == idCotizador);
    }

    public Task<OT_Solicitud?> GetSolicitudBySolicitanteIdAsync(int idSolicitante, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<OT_FaseHistoria> GetUltimaFaseHistoriaAsync(int idSolicitud)
    {
        var ot_solFaseHist = await _dbContext.OT_FaseHistoria
            .Include(i=>i.IdEstatusFaseNavigation)
            .Where(w => w.IdSolicitud == idSolicitud)
            .OrderByDescending(o => o.IdFaseHistoria)
            .FirstOrDefaultAsync();

        return ot_solFaseHist!;
    }
}
