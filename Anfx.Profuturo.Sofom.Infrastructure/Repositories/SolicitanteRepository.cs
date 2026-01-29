using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class SolicitanteRepository(ApplicationDbContext dbContext) : ISolicitanteRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<int> AddAsync(OT_Solicitante solicitante)
    {
        await _dbContext.OT_Solicitante.AddAsync(solicitante);
        return solicitante.IdSolicitante;
    }

    public async Task<OT_Solicitante?> GetByIdAsync(int idSolicitante, CancellationToken cancellationToken = default)
    {
        var solicitante = await _dbContext.OT_Solicitante
            .Include(i => i.OT_SolicitantePF)
            .Include(i => i.OT_SolicitantePFCuentaBancaria)
            .Include(i => i.OT_SolicitanteDireccion)
            .SingleOrDefaultAsync(r => r.IdSolicitante == idSolicitante);
        return solicitante;
    }

    public async Task<OT_Solicitante?> GetByIdSolicitudAsync(int idSolicitud, CancellationToken cancellationToken = default)
    {
        var solicitud = await _dbContext.OT_Solicitud.SingleOrDefaultAsync(r => r.IdSolicitud == idSolicitud);
        if (solicitud == null) return null;
        var solicitante = await _dbContext.OT_Solicitante
           .Include(i => i.OT_SolicitantePF)
           .Include(i => i.OT_SolicitantePFCuentaBancaria)
           .Include(i => i.OT_SolicitanteDireccion)
           .SingleOrDefaultAsync(r => r.IdSolicitante == solicitud.IdSolicitante);
        return solicitante;
    }

    public async Task UpdateAsync(OT_Solicitante solicitante)
    {
        _dbContext.OT_Solicitante.Update(solicitante);
        await Task.CompletedTask;
    }
}