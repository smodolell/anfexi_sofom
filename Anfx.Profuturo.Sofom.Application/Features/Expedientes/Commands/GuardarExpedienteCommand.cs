using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;

namespace Anfx.Profuturo.Sofom.Application.Features.Expedientes.Commands;

public record GuardarExpedienteCommand(
    string Folio,
    int IdTipoDocumento,
    string Nombre,
    string MIME,
    string Documento
) : IRequest<ApiResponseDto<bool>>;


internal class GuardarExpedienteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<GuardarExpedienteCommand, ApiResponseDto<bool>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<ApiResponseDto<bool>> Handle(GuardarExpedienteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var cotizador = await _unitOfWork.Cotizadores
                .GetByFolioAsync(request.Folio);

            if (cotizador == null)
            {
                return ApiResponseDto<bool>.NotFoundResponse("No se encontró el cotizador con el folio proporcionado.");
            }

            var solicitud = await _unitOfWork.Solicitudes
                .GetSolicitudByCotizadorIdAsync(cotizador.IdCotizador);
            if (solicitud == null)
            {
                return ApiResponseDto<bool>.NotFoundResponse("No se encontró el Solicitud con el folio proporcionado.");
            }

            var solicitante = await _unitOfWork.Solicitudes.GetSolicitanteByIdSolicitudAsync(solicitud.IdSolicitud);
            if (solicitante == null)
            {
                return ApiResponseDto<bool>.NotFoundResponse("No se encontró el Solicitante asociado a la solicitud.");
            }

            var tipoPersona = 2;

            await _unitOfWork.Expedientes.CreateExpedienteBySolicitanteId(
                solicitante.IdSolicitante,
                tipoPersona
            );

            return ApiResponseDto<bool>.SuccessResponseWithData(true, "Expediente guardado con éxito.");
        }
        catch (Exception ex)
        {
            return ApiResponseDto<bool>.ErrorResponse(ex.Message, 500);
        }
    }
}

