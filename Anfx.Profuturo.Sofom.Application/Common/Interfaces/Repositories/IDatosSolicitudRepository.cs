using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface IDatosSolicitudRepository
{
    Task AddAsync(URL_DatosSolicitud datosSolicitud);
}
