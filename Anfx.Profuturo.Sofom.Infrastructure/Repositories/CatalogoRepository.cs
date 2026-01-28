using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class CatalogoRepository(ApplicationDbContext dbContext) : ICatalogoRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<bool> ExistePlazoAsync(int plazo)
    {
        return await _dbContext.COT_Plazo.AnyAsync(p => p.Plazo == plazo);
    }

    public async Task<SB_Periodicidad?> GetPeriodicidadByIdAsync(int idPeriodicidad, CancellationToken cancellationToken = default)
    {
        return await _dbContext.SB_Periodicidad
            .SingleOrDefaultAsync(p => p.IdPeriodicidad == idPeriodicidad, cancellationToken);
    }

    public async Task<COT_Plazo?> GetPlazoByValueAsync(int plazo, CancellationToken cancellationToken = default)
    {
        return await _dbContext.COT_Plazo
            .SingleOrDefaultAsync(p => p.Plazo == plazo, cancellationToken);
    }

    public async Task<bool> PlazoPerteneceAlPlanAsync(int plazo, int idPlan)
    {
        return await _dbContext.COT_PlanPlazo
            .Include(i => i.IdPlazoNavigation)
            .AnyAsync(p => p.IdPlazoNavigation.Plazo == plazo && p.IdPlan == idPlan);
    }
}
