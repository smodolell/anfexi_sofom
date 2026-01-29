using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;


namespace Anfx.Profuturo.Sofom.Application.Features.Documentos.Queries;

internal class GetEstatusTramiteQueryHandler(IUnitOfWork unitOfWork, IFaseService faseService) : IRequestHandler<GetEstatusTramiteQuery, ApiResponseDto<DocumentDto>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IFaseService _faseService = faseService;

    public async Task<ApiResponseDto<DocumentDto>> Handle(GetEstatusTramiteQuery request, CancellationToken cancellationToken)
    {
        var cot_cotiza = await _unitOfWork.Cotizadores.GetByFolioAsync(request.Folio); 
        if(cot_cotiza == null)
        {
            return ApiResponseDto<DocumentDto>.NotFoundResponse("No se encontró el cotizador con el folio proporcionado.");
        }
        var ot_sol = await _unitOfWork.Solicitudes.GetSolicitudByCotizadorIdAsync(cot_cotiza.IdCotizador);
        if(ot_sol == null)
        {
            return ApiResponseDto<DocumentDto>.NotFoundResponse("No se encontró la solicitud asociada al cotizador.");
        }

        if (ot_sol.OT_FaseHistoria.Where(w => w.IdSolicitud == ot_sol.IdSolicitud).Count() > 0)
        {
            var ot_solFaseHist = await _unitOfWork.Solicitudes.GetUltimaFaseHistoriaAsync(ot_sol.IdSolicitud);

            var ot_fase = await _unitOfWork.Fases.GetAll();

            var unaFase = await _unitOfWork.Solicitudes.GetUltimaFaseHistoriaAsync(ot_sol.IdSolicitud); ;
            var fase = await _unitOfWork.Fases.GetByIdAsync(unaFase.IdFase);
            var unaFase_OT_EstatusFase = unaFase.IdEstatusFaseNavigation;

            var documento = new DocumentDto
            {
                estadoFase = unaFase_OT_EstatusFase.Titulo ?? "",
                estadoSolicitud = fase.NombreFase,
                fechaOperacion = unaFase.FechaUltimaModificacion.ToString() ?? "",
                comentario = unaFase.Comentario ?? "",
                success = true,
                historiaFases = _faseService.ObtenerFaltantes(request.Folio),
                
            };

            return ApiResponseDto<DocumentDto>.SuccessResponseWithData(documento, "Estatus de trámite obtenido con éxito.");
        }

        return ApiResponseDto<DocumentDto>.ErrorResponse("RRO",500);
    }


}

