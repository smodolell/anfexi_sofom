using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Steps;

public class GuardarDatosAdicionalesStep(IUnitOfWork unitOfWork, IDatosSolicitudRepository datosSolicitudRepository) : ISagaStep<CreateSolicitudContext>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IDatosSolicitudRepository _datosSolicitudRepository = datosSolicitudRepository;

    public Task<Result> CompensateAsync(CreateSolicitudContext context)
    {
        throw new NotImplementedException();
    }

    public async Task<Result> ExecuteAsync(CreateSolicitudContext context)
    {

        var model = context.Model;
        try
        {
            var datosSolicitud = new URL_DatosSolicitud
            {
                Folio = context.Folio,
                AvisoPrivacidad = model.AvisoPrivacidad,
                Ubicacion = model.Ubicacion,
                PermisoCamara = model.PermisoUsoCamara,
                PermisoMicrofono = model.PermisoUsoMicrofono,
                FechaInforme = model.FechaInforme,
                ConceptoInforme = model.ConceptosInforme,
                FolioConfirmacion = model.FolioConfirmacion
            };

            await _datosSolicitudRepository.AddAsync(datosSolicitud);
            await _unitOfWork.CommitTransactionAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Result.Error(ex.Message);
        }

    }
}