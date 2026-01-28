using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface ICatalogoRepository
{
    Task<SB_Periodicidad?> GetPeriodicidadByIdAsync(int idPeriodicidad,CancellationToken cancellationToken = default);
    Task<COT_Plazo?> GetPlazoByValueAsync(int plazo ,CancellationToken cancellationToken = default);

    Task<bool> ExistePlazoAsync(int plazo);
    Task<bool> PlazoPerteneceAlPlanAsync(int plazo, int idPlan);
}
