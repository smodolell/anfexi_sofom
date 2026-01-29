using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class DatosSolicitudRepository(ApplicationDbContext dbContext) : IDatosSolicitudRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task AddAsync(URL_DatosSolicitud datosSolicitud)
    {
        await _dbContext.URL_DatosSolicitud.AddAsync(datosSolicitud);
    }
}
