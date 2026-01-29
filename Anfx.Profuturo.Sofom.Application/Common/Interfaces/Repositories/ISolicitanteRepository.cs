using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface ISolicitanteRepository
{

    Task<OT_Solicitante?> GetByIdAsync(int idSolicitante, CancellationToken cancellationToken = default);

    Task<OT_Solicitante?> GetByIdSolicitudAsync(int idSolicitud, CancellationToken cancellationToken = default);

    Task<int> AddAsync(OT_Solicitante solicitante);
    Task UpdateAsync(OT_Solicitante solicitante);

}
