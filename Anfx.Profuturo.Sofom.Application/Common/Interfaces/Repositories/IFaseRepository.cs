using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface IFaseRepository
{
    Task<List<OT_Fase>> GetAll();
    Task<OT_Fase?> GetByIdAsync(int idFase);

    Task SaveFaseSolicitudAsync(int idSolicitud ,string clave,bool completo = true);
}
