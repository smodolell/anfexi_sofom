using Anfx.Profuturo.Sofom.Application.Common.DTOs;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.Queries;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.Services;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Anfx.Profuturo.Sofom.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DocumentoController(
    IMediator mediator,
    IBitacoraService bitacoraService,
    ILogger<DocumentoController> logger) : ControllerBase
{
    private readonly IMediator _mediator = mediator;
    private readonly IBitacoraService _bitacoraService = bitacoraService;
    private readonly ILogger<DocumentoController> _logger = logger;

    /// <summary>
    /// Obtener Documento
    /// </summary>
    /// <remarks>Devulve documento segun el Folio y tipo de documento</remarks>
    /// <param name="Folio">Folio de la Solicitud</param>
    /// <param name="IdTipoDocumento">Tipo de Documento</param>
    /// <returns></returns>
    [HttpGet]
    [Route("api/Documentos/")]
    public async Task<DocumentoModel> DevolverDocumentos(string Folio, int IdTipoDocumento)
    {
        _logger.LogInformation("Iniciando [DevolverDocumentos] con Folio: {IdFolio}, Tipo: {IdTipoDocumento}", Folio, IdTipoDocumento);

        DocumentoModel result = new DocumentoModel();
        try
        {


            _bitacoraService.GuardarRequest("Documentos", "", Folio);
            var resultQuery = await _mediator.Send(new GetDocumentoQuery(Folio, IdTipoDocumento));
            if (resultQuery.Success)
            {
                result = resultQuery.Data!;
            }
            _bitacoraService.GuardarResponse(result, "Documento");
            return result;
        }
        catch (Exception ex)
        {
            _bitacoraService.GuardarResponse("Documentos", ex.Message);
            _logger.LogError(ex, "Error en [DevolverDocumentos]: ocurrió un error inesperado");
            return result;
        }

    }

    /// <summary>
    /// Consultar Estatus Tramite
    /// </summary>
    /// <remarks>Devuelve el estatus de tramite actual</remarks>
    /// <param name="Folio">Folio de la Solicitud</param>
    /// <returns></returns>
    [HttpGet]
    [Route("api/consultar-estatus-tramite/")]
    public async Task<ApiResponseDto<DocumentDto>> ConsultarEstatusTramite(string Folio)
    {
        _logger.LogInformation("Iniciando [ConsultarEstatusTramite] con Folio: {Folio}", Folio);

        try
        {
            return await _mediator.Send(new GetEstatusTramiteQuery(Folio));
            
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en [ConsultarEstatusTramite]: ocurrió un error inesperado");
            throw;
        }

    }

    //[HttpPost]
    //[Route("api/GuardarExpediente/")]
    //public ExpedienteModelRespuesta GuardarExpediente(ExpedienteModel model)
    //{
    //    _logger.LogInformation("Iniciando [GuardarExpedinte] Datos: {model}", model);
    //    try
    //    {
    //        _bitacoraService.GuardarRequest("Expediente", string.Empty, model);

    //        ExpedienteModelRespuesta respuesta = new ExpedienteModelRespuesta();

    //        var errores = _expedienteService.ValidaEntrada(model);
    //        _logger.LogInformation("Ejecuando [ExpedienteService][ValidaEntrada] Datos: {errores}", errores);
    //        if (errores == null)
    //        {
    //            respuesta = _expedienteService.Guardar(model);
    //            _logger.LogInformation("Respuesta [ExpedienteService][Guardar] Datos: {respuesta}", respuesta);
    //        }

    //        else
    //        {
    //            respuesta.Errores = errores;
    //        }


    //        _bitacoraService.GuardarResponse(respuesta, string.Empty);
    //        return respuesta;
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error en [GuardarExpediente]: ocurrió un error inesperado");
    //        throw;
    //    }

    //}
}
