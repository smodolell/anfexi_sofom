using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Contratos.Services;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Sagas;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;
using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Services;
using Anfx.Profuturo.Sofom.Application.Interfaces;
using Ardalis.Result.FluentValidation;
using FluentValidation;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Commands;

public record ConfirmarCotizacionCommand(CotizadorOpcionDto model) : IRequest<Result<ConfirmarCotizacionDto>>;


internal class ConfirmarCotizacionCommandHandler(
    ICotizadorService cotizadorService,
    ISolicitudService solicitudService,
    IReestructuracionService reestructuraService,
    ITablaAmortizacionService tablaAmortizacionService,
    ICatalogoRepository _catalogoRepository,
    IValidator<CotizadorOpcionDto> validator, ILogger<ConfirmarCotizacionCommandHandler> logger
) : IRequestHandler<ConfirmarCotizacionCommand, Result<ConfirmarCotizacionDto>>
{
    private readonly ICotizadorService _cotizadorService = cotizadorService;
    private readonly ISolicitudService _solicitudService = solicitudService;
    private readonly IReestructuracionService _reestructuraService = reestructuraService;
    private readonly ITablaAmortizacionService _tablaAmortizacionService = tablaAmortizacionService;
    private readonly ICatalogoRepository catalogoRepository = _catalogoRepository;
    private readonly IValidator<CotizadorOpcionDto> _validator = validator;
    private readonly ILogger<ConfirmarCotizacionCommandHandler> _logger = logger;

    public async Task<Result<ConfirmarCotizacionDto>> Handle(ConfirmarCotizacionCommand request, CancellationToken cancellationToken)
    {
        var validateResult = await _validator.ValidateAsync(request.model);
        if (!validateResult.IsValid)
        {
            return Result.Invalid(validateResult.AsErrors());
        }

        var model = request.model;


        try
        {
            if (model.EsReestructura == 1)
            {
                await ProcesarReestructuracionAsync(model);
            }
            else
            {
                return await ProcesarCotizacionNormalAsync(model);
            }
            return Result.Success(new ConfirmarCotizacionDto());

        }
        catch (Exception ex)
        {

            _logger.LogError(ex, "Error en confirmación de cotización");
            return Result.Error(ex.Message);
        }

    }

    private async Task<Result> ProcesarReestructuracionAsync(CotizadorOpcionDto opcion)
    {

        var context = new ConfirmarCotizacionContext
        {
            Opcion = opcion
        };

        var saga = new SagaOrchestrator<ConfirmarCotizacionContext>();

        saga.AddStep(new StepReestructurarIMSS(_reestructuraService));
        saga.AddStep(new StepReestructurarIMSSUpdateSolicitd(_reestructuraService));
        saga.AddStep(new StepGenerarTablaAmortizacion(_tablaAmortizacionService));

        var result = await saga.ExecuteAsync(context);

        if (result.IsSuccess)
        {
        }

        return result;
    }

    private async Task<Result> ProcesarCotizacionNormalAsync(CotizadorOpcionDto opcion)
    {
        _logger.LogDebug("Procesando cotización normal");
        var context = new ConfirmarCotizacionContext
        {
            Opcion = opcion
        };


        var saga = new SagaOrchestrator<ConfirmarCotizacionContext>();


        saga.AddStep(new StepCrearCotizador(_cotizadorService));
        saga.AddStep(new StepCrearSolicitud(_solicitudService));
        saga.AddStep(new StepGenerarTablaAmortizacion(_tablaAmortizacionService));
        saga.AddStep(new StepGenerarCAT());




        var result = await saga.ExecuteAsync(context);

        if (result.IsSuccess)
        {
        }

        return result;
    }

}

