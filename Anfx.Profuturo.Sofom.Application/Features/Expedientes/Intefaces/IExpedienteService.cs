using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Features.Expedientes.Intefaces;

public interface IExpedienteService
{

    Task<Result> CreateExpediente(int solicitanteId,int tipoPersona,CancellationToken cancellationTokenct);



    //Task<EXP_Expediente> GetOrCreateExpedienteAsync(
    //    int solicitanteId,
    //    int tipoPersona,
    //    CancellationToken ct);

    //Task ActualizarEstadoDocumentoAsync(
    //    int expedienteId,
    //    int tipoDocumentoId,
    //    int usuarioId,
    //    CancellationToken ct);

    //Task VerificarYActualizarFaseAsync(
    //    string folio,
    //    int solicitudId,
    //    int usuarioId,
    //    CancellationToken ct);

    //Task<bool> ExisteExpedienteParaSolicitanteAsync(
    //    int solicitanteId,
    //    int tipoPersona,
    //    CancellationToken ct);
}
