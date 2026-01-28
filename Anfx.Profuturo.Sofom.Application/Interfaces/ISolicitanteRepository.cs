using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface ISolicitanteRepository
{



    Task<OT_Solicitante?> GetByIdSolicitudAsync(int idSolicitud, CancellationToken cancellationToken = default);

    Task<int> AddAsync(OT_Solicitante solicitante);

}
