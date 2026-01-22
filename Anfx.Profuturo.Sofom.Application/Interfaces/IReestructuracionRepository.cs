using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface IReestructuracionRepository
{
    Task<RC_Reestructuracion?> GetByIdAsync(int idSolicitud);

}
