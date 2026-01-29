using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class SolicitudRepository(ApplicationDbContext dbContext, IConsecutivoService consecutivoService) : ISolicitudRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IConsecutivoService _consecutivoService = consecutivoService;

    public async Task<int> AddAsync(OT_Solicitud solicitud)
    {

        var result = await _consecutivoService.ObtenerSiguienteConsecutivoAsync("OT_Solicitud");
        if (!result.Success)
        {
            throw new Exception($"No se pudo obtener el consecutivo para OT_Solicitud: {result.ErrorMessage}");
        }
        var idSolicitud = result.ConsecutivoGenerado;
        await _dbContext.OT_Solicitud.AddAsync(solicitud);
        await _dbContext.SaveChangesAsync();
        return idSolicitud;
    }

    public Task AsignarSolicitanteAsync(int idSolicitud, int idSolicitante)
    {
        throw new NotImplementedException();
    }

    public async Task CreateSolicitudCotizador(int idSolicitud, int idCotizador)
    {
        var solicitudCotizador = await _dbContext.COT_SolicitudCotizador.SingleOrDefaultAsync(r => r.IdSolicitud == idSolicitud
            && r.IdCotizador == idCotizador);
        if (solicitudCotizador != null) return;

        var solicitud = await _dbContext.OT_Solicitud.SingleOrDefaultAsync(r => r.IdSolicitud == idSolicitud);
        var cotizador = await _dbContext.COT_Cotizador.SingleOrDefaultAsync(c => c.IdCotizador == idCotizador);
        if (solicitud != null && cotizador != null)
        {
            solicitudCotizador = new COT_SolicitudCotizador
            {
                IdSolicitud = idSolicitud,
                IdCotizador = idCotizador
            };
            _dbContext.OT_Solicitud.Update(solicitud);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task<OT_Solicitud?> GetByIdAsync(int idSolicitud)
    {
        return await _dbContext.OT_Solicitud
            .Include(i => i.IdCotizadorNavigation)
            .SingleOrDefaultAsync(s => s.IdSolicitud == idSolicitud);
    }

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
            .Include(i => i.IdEstatusFaseNavigation)
            .Where(w => w.IdSolicitud == idSolicitud)
            .OrderByDescending(o => o.IdFaseHistoria)
            .FirstOrDefaultAsync();

        return ot_solFaseHist!;
    }

    public void Update(OT_Solicitud solicitud)
    {
        _dbContext.OT_Solicitud.Update(solicitud);
    }

    public Task UpdateAsync(OT_Solicitud solicitud)
    {
        throw new NotImplementedException();
    }

    public Task UpdateEstatusAsync(int idSolicitud, int idStatus)
    {
        throw new NotImplementedException();
    }
}
