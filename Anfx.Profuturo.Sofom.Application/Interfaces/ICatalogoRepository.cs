using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface ICatalogoRepository
{
    Task<SB_Periodicidad?> GetPeriodicidadByIdAsync(int idPeriodicidad,CancellationToken cancellationToken = default);
}
