using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Steps;
using Anfx.Profuturo.Sofom.Domain.Entities;

public class ActualizarFaseReestructuraStep(
    IUnitOfWork unitOfWork,
    ISolicitudRepository solicitudRepository,
    IReestructuracionRepository reestructuracionRepository
) : ISagaStep<CreateSolicitudContext>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ISolicitudRepository _solicitudRepository = solicitudRepository;
    private readonly IReestructuracionRepository _reestructuracionRepository = reestructuracionRepository;
    public Task<Result> CompensateAsync(CreateSolicitudContext context)
    {
        throw new NotImplementedException();
    }

    public async Task<Result> ExecuteAsync(CreateSolicitudContext context)
    {
        var solicitud = await _solicitudRepository.GetByIdAsync(context.IdSolicitud);
        if (solicitud == null) return Result.NotFound("Solicitud no existe");
        var reestructura = await _reestructuracionRepository.GetByIdSolicitudAsync(solicitud.IdSolicitud);
        if (reestructura == null) return Result.NotFound("Reestructura no encontrada");

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            solicitud.IdEstatusSolicitud = 35;
            reestructura.IdEstatusSolicitud = 8;

            await GuardarFaseReestructuracion(reestructura, "SOL", true, solicitud.IdAsesor);
            await GuardarFaseReestructuracion(reestructura, "DOC", false, solicitud.IdAsesor);

            await _reestructuracionRepository.UpdateAsync(reestructura);
            await _solicitudRepository.UpdateAsync(solicitud);

            await _unitOfWork.CommitTransactionAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Result.Error(ex.Message);
        }
    }


    private async Task<Result> GuardarFaseReestructuracion(RC_Reestructuracion reestructura, string claveFase, bool completo, int idAsesor)
    {
        var proceso = await _reestructuracionRepository.GetProcesoByClaveFase(claveFase);
        if (proceso == null)
            return Result.Error("Proceso no encontrada");

        var procesoHistorial = reestructura.RC_ProcesoHistorial.FirstOrDefault(r => r.IdProceso == proceso.IdProceso);

        if (procesoHistorial != null)
        {
            procesoHistorial.IdEstadoProceso = 2;
            procesoHistorial.FechaUltimaModificacion = DateTime.Now;
        }
        else
        {
            var model = new RC_ProcesoHistorial
            {
                IdReestructuracion = reestructura.IdReestructuracion,
                IdProceso = proceso.IdProceso,
                IdEstadoProceso = completo ? 2 : 1,
                FechaRegistro = DateTime.Now,
                FechaUltimaModificacion = DateTime.Now,
                Comentarios = "Prestamo por VoiceBot",
                EsProcesoActual = true,
                IdUsuario = idAsesor
            };
            reestructura.RC_ProcesoHistorial.Add(model);
        }

        return Result.Success();
    }
}