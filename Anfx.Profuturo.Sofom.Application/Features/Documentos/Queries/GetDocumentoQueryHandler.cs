using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.Services;

namespace Anfx.Profuturo.Sofom.Application.Features.Documentos.Queries;

internal class GetDocumentoQueryHandler : IRequestHandler<GetDocumentoQuery, ApiResponseDto<DocumentoModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDocumentoService _documentoService;

    public GetDocumentoQueryHandler(IUnitOfWork unitOfWork, IDocumentoService documentoService)
    {
        _unitOfWork = unitOfWork;
        _documentoService = documentoService;
    }

    public async Task<ApiResponseDto<DocumentoModel>> Handle(GetDocumentoQuery request, CancellationToken cancellationToken)
    {
        var result = new DocumentoModel
        {
            Folio = request.Folio,
            IdTipoDocumento = request.IdTipoDocumento,
        };

       var  nombreArchivo = _unitOfWork.Documentos.GetNombreDocumento(request.IdTipoDocumento);

        var cotizador = await _unitOfWork.Cotizadores.GetByFolioAsync(result.Folio);
        if (cotizador != null)
        {
            var idSolicitud = cotizador.OT_Solicitud.First().IdSolicitud;
            result.Nombre = nombreArchivo;

            byte[] documentoString = GenerarDocumento(idSolicitud, nombreArchivo);
            result.Documento = documentoString;

        }

        return ApiResponseDto<DocumentoModel>.SuccessResponse();
    }

    private byte[] GenerarDocumento(int idSolicitud, string nombreArchivo)
    {
        if (nombreArchivo == "DocumentoCompletoIMSS")
        {
            var model = _documentoService.GenerarPdfCompleto(idSolicitud);
            byte[] byteArray = model.Result.ToArray();
            return byteArray;
        }
        else if (nombreArchivo == "DocumentoCompletoPensiones")
        {
            var model = _documentoService.GenerarPdfCompletoPensiones(idSolicitud);
            byte[] byteArray = model.Result.ToArray();
            return byteArray;
        }
        else
        {
            var model = _documentoService.CrearPdfDocContractuales(idSolicitud, nombreArchivo);
            byte[] byteArray = model.Result.ToArray();
            return byteArray;
        }

    }
}