using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class CatalogoRepository(ApplicationDbContext dbContext) : ICatalogoRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<SB_Periodicidad?> GetPeriodicidadByIdAsync(int idPeriodicidad, CancellationToken cancellationToken = default)
    {
        return await _dbContext.SB_Periodicidad
            .SingleOrDefaultAsync(p => p.IdPeriodicidad == idPeriodicidad,cancellationToken);
    }
}
