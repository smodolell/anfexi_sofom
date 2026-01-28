using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class SolicitanteRepository : ISolicitanteRepository
{
    public Task<int> AddAsync(OT_Solicitante solicitante)
    {
        throw new NotImplementedException();
    }

    public Task<OT_Solicitante?> GetByIdSolicitudAsync(int idSolicitud, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}