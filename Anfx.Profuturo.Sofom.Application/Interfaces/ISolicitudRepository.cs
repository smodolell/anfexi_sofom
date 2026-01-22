using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface ISolicitudRepository
{

    Task<OT_Solicitud?> GetSolicitudByCotizadorIdAsync(int idCotizador);
    Task<OT_Solicitud?> GetSolicitudBySolicitanteIdAsync(int idSolicitante, CancellationToken cancellationToken = default);
    Task<OT_FaseHistoria> GetUltimaFaseHistoriaAsync(int idSolicitud);

    Task<OT_Solicitante?> GetSolicitanteByIdSolicitudAsync(int idSolicitud);
}
