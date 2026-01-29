using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface ISolicitudRepository
{

    Task<OT_Solicitud?> GetByIdAsync(int idSolicitud);
    Task<OT_Solicitud?> GetSolicitudByCotizadorIdAsync(int idCotizador);
    Task<OT_Solicitud?> GetSolicitudBySolicitanteIdAsync(int idSolicitante, CancellationToken cancellationToken = default);
    Task<OT_FaseHistoria> GetUltimaFaseHistoriaAsync(int idSolicitud);
    Task<OT_Solicitante?> GetSolicitanteByIdSolicitudAsync(int idSolicitud);


    Task<int> AddAsync(OT_Solicitud solicitud);
    Task UpdateAsync(OT_Solicitud solicitud);
    Task CreateSolicitudCotizador(int solicitudId, int idCotizador);
    void Update(OT_Solicitud solicitud);
    Task UpdateEstatusAsync(int idSolicitud, int idStatus);



    Task AsignarSolicitanteAsync(int idSolicitud, int idSolicitante);
   




}
public interface ISolicitudCotizadorRepository
{
    Task AddAsync(int idCotizador, int idSolicitud);
}

