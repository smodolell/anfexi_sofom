using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Factories;
using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Steps;
using System.ComponentModel.DataAnnotations.Schema;

namespace Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Commands;

public record CreateSolicitudCommand(SolicitudModel Model) : IRequest<Result<CreateSolicitudDto>>;

internal class CreateSolicitudCommandHandler(
    IUnitOfWork unitOfWork,
    ICotizadorRepository cotizadorRepository,
    ISolicitudRepository solicitudRepository,
    ISolicitanteRepository solicitanteRepository,
    IReestructuracionRepository reestructuracionRepository,
    IUsuarioRepository usuarioRepository,
    ICatalogoRepository catalogoRepository,
    IConsecutivoService consecutivoService,
     ISolicitudSagaFactory solicitudSagaFactory
) : IRequestHandler<CreateSolicitudCommand, Result<CreateSolicitudDto>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ICotizadorRepository _cotizadorRepository = cotizadorRepository;
    private readonly ISolicitudRepository _solicitudRepository = solicitudRepository;
    private readonly ISolicitanteRepository _solicitanteRepository = solicitanteRepository;
    private readonly IReestructuracionRepository _reestructuracionRepository = reestructuracionRepository;
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly ICatalogoRepository _catalogoRepository = catalogoRepository;
    private readonly IConsecutivoService _consecutivoService = consecutivoService;
    private readonly ISolicitudSagaFactory _solicitudSagaFactory = solicitudSagaFactory;

    public async Task<Result<CreateSolicitudDto>> Handle(CreateSolicitudCommand request, CancellationToken cancellationToken)
    {

        var model = request.Model;
        var cotizador = await _cotizadorRepository.GetByFolioAsync(model.Folio);
        if (cotizador == null)
        {
            return Result.NotFound("Cotizador no encotrado");
        }
        var solicitud = await _solicitudRepository.GetSolicitudByCotizadorIdAsync(cotizador.IdCotizador);
        if (solicitud == null)
        {
            return Result.NotFound("Solicitud no encotrado");
        }

        var rees = await _reestructuracionRepository.GetByIdSolicitudAsync(solicitud.IdSolicitud);


        //var saga = new SagaOrchestrator<CreateSolicitudContext>();

        var context = new CreateSolicitudContext
        {
            Folio = cotizador.Folio,
            IdSolicitante = solicitud.IdSolicitante ?? 0,
            EsReestructuracion = rees != null,
            Model = model,
        };



        var saga = _solicitudSagaFactory.CreateSolicitudSaga(context.EsReestructuracion);

        var sagaResult = await saga.ExecuteAsync(context);

       

        //if (rees != null)
        //{
        //    saga.AddStep(new ActualizarSolicitanteStep(
        //        _unitOfWork,
        //        _solicitanteRepository,
        //        _catalogoRepository,
        //        _consecutivoService
        //    ));
        //    saga.AddStep(new ActualizarFaseReestructuraStep());
        //}
        //else
        //{
        //    saga.AddStep(new CrearSolicitanteStep());
        //    saga.AddStep(new ActualizarFaseStep());
        //    saga.AddStep(new CrearExpedienteStep());
        //}

        //saga.AddStep(new GuardadDatosAdicionalesStep());



        var result = await saga.ExecuteAsync(context);
        if (result.IsSuccess)
        {

        }
        return Result.Error();
    }
}









internal class CreateSolicitudDto
{
    public List<SolicitudDto> lista { get; set; }
    public string folio { get; set; }
}


public class SolicitudDto
{
    public string Folio { get; set; }
    public string Nombre { get; set; }
    public string ApellidoPaterno { get; set; }
    public string ApellidoMaterno { get; set; }
    public string CURP { get; set; }
    public string NSS { get; set; }
    public string NumeroEmpleado { get; set; }
    public string estadoSolicitud { get; set; }
    public string estadoFase { get; set; }
    public string folioSuapSipre { get; set; }
    public string esReestructura { get; set; }
    [NotMapped]
    public List<FaseItem> HistoriaFases { get; set; }
}

public class FaseItem
{
    public string Fase { get; set; }
    public string EstadoFase { get; set; }
    public string fechaOperacion { get; set; }
    public string comentario { get; set; }
}
