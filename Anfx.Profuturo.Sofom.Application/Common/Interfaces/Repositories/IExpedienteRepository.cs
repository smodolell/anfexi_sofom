namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface IExpedienteRepository
{

    Task CreateExpedienteBySolicitanteId(int idSolicitante, int tipoPersona);


  
    //Task<EXP_Expediente?> ObtenerPorSolicitanteAsync(
    //int solicitanteId,
    //int tipoPersona,
    //CancellationToken ct);

    //Task AgregarAsync(EXP_Expediente expediente, CancellationToken ct);
    //Task ActualizarAsync(EXP_Expediente expediente, CancellationToken ct);

    //// Documentos del expediente
    //Task<List<EXP_DocumentoConfig>> ObtenerDocumentosFaltantesAsync(
    //    int expedienteId,
    //    CancellationToken ct);

    //Task AgregarDocumentosAsync(
    //    int expedienteId,
    //    IEnumerable<EXP_DocumentoConfig> documentos,
    //    CancellationToken ct);

    //Task ActualizarEstadoDocumentoAsync(
    //    int expedienteDocumentoId,
    //    EXP_e EstadoDocumento estado,
    //    int usuarioId,
    //    string comentario,
    //    CancellationToken ct);
}
