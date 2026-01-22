//using Anfx.Profuturo.Sofom.Application.Features.Expedientes.Intefaces;
//using Anfx.Profuturo.Sofom.Application.Interfaces;
//using Anfx.Profuturo.Sofom.Domain.Entities;

//namespace Anfx.Profuturo.Sofom.Application.Features.Expedientes.Services;

//public class ExpedienteService(IUnitOfWork unitOfWork) : IExpedienteService
//{
//    private readonly IUnitOfWork _unitOfWork = unitOfWork;

//    public async Task<Result> CreateExpediente(int idSolicitante, int tipoPersona, CancellationToken cancellationToken)
//    {

//        var solicitud = await _unitOfWork.Solicitudes.GetSolicitudBySolicitanteIdAsync(idSolicitante, cancellationToken);
//        if (solicitud == null)
//        {
//            return Result.NotFound("No se encontró una solicitud asociada al solicitante.");
//        }
//        var cotizador = await _unitOfWork.Cotizadores.GetById(solicitud.IdCotizador, cancellationToken);

//        if (cotizador == null)
//        {
//            return Result.NotFound("No se encontró un cotizador asociado a la solicitud.");
//        }

//        var idExpediente = _unitOfWork.GetConsecutivoId("EXP_Expediente");
//        var idUsuario = solicitud.IdAsesor;
//        var idAgencia = cotizador.IdAgencia ?? 0;

//        var itemDb = new EXP_Expediente
//        {
//            IdExpediente = idExpediente,
//            IdDuenioExpediente = idSolicitante,
//            IdQuePersona = tipoPersona
//        };

//        await _unitOfWork.Expedientes.AddAsync(itemDb, cancellationToken);
//       var documentosFaltantes= await  _unitOfWork.Expedientes.GetDocumentosFaltantes(idUsuario, idAgencia, idExpediente, cancellationToken);
//        if (documentosFaltantes.Any())
//        {
//            foreach (var doc in documentosFaltantes)
//            {
//                var expedienteDocumento = new EXP_ExpedienteDocumento
//                {
//                    IdExpedienteDocumento = _unitOfWork.GetConsecutivoId("EXP_ExpedienteDocumento"),
//                    IdExpediente = idExpediente,
//                    IdDocumentoConfig = doc.IdDocumentoConfig,
//                    Estatus = "PENDIENTE",
//                    FechaCreacion = DateTime.UtcNow,
//                    UsuarioCreacion = idUsuario
//                };
//                await _unitOfWork.Expedientes.AddDocumentoAsync(expedienteDocumento, cancellationToken);
//            }
//        }
       

//    }
//}
////public class ExpedienteService : IExpedienteService
////{
////    private readonly IExpedienteRepository _expedienteRepository;
////    private readonly ISolicitudRepository _solicitudRepository;
////    private readonly IFaseService _faseService;
////    private readonly ILogger<ExpedienteService> _logger;

////    public async Task<EXP_Expediente> GetOrCreateExpedienteAsync(
////        int solicitanteId,
////        int tipoPersona,
////        CancellationToken ct)
////    {
////        var expediente = await _expedienteRepository.ObtenerPorSolicitanteAsync(solicitanteId, tipoPersona, ct);

////        if (expediente != null)
////        {
////            // Crear documentos faltantes si ya existe
////            await CrearDocumentosFaltantesAsync(expediente, ct);
////            return expediente;
////        }

////        // Crear nuevo expediente
////        return await CrearNuevoExpedienteAsync(solicitanteId, tipoPersona, ct);
////    }

////    private async Task CrearDocumentosFaltantesAsync(Expediente expediente, CancellationToken ct)
////    {
////        var documentosFaltantes = await _expedienteRepository
////            .ObtenerDocumentosFaltantesAsync(expediente.Id, ct);

////        if (documentosFaltantes.Any())
////        {
////            await _expedienteRepository.AgregarDocumentosAsync(
////                expediente.Id,
////                documentosFaltantes,
////                ct);
////        }
////    }

////    private async Task<Expediente> CrearNuevoExpedienteAsync(
////        int solicitanteId,
////        TipoPersona tipoPersona,
////        CancellationToken ct)
////    {
////        var expediente = Expediente.Crear(solicitanteId, tipoPersona);
////        await _expedienteRepository.AgregarAsync(expediente, ct);

////        // Crear documentos iniciales
////        var documentosConfig = await _expedienteRepository
////            .ObtenerDocumentosConfigPorTipoPersonaAsync(tipoPersona, ct);

////        await _expedienteRepository.AgregarDocumentosAsync(
////            expediente.Id,
////            documentosConfig,
////            ct);

////        return expediente;
////    }

////    public async Task VerificarYActualizarFaseAsync(
////        string folio,
////        int solicitudId,
////        int usuarioId,
////        CancellationToken ct)
////    {
////        var expedientesCargados = await _expedienteRepository
////            .ObtenerEstadoCompletitudPorFolioAsync(folio, ct);

////        if (expedientesCargados.EstaCompleto)
////        {
////            // Actualizar múltiples fases
////            var fasesAActualizar = new[] { "DOC", "CERT", "MCTRL", "VM", "PLD" };

////            foreach (var claveFase in fasesAActualizar)
////            {
////                await _faseService.ActualizarFaseSolicitudAsync(
////                    solicitudId,
////                    claveFase,
////                    usuarioId,
////                    completada: claveFase == "DOC", // Solo DOC se marca completa
////                    ct);
////            }

////            // Actualizar estatus de solicitud
////            await _solicitudRepository.ActualizarEstatusAsync(
////                solicitudId,
////                EstatusSolicitud.ExpedienteCompleto,
////                ct);
////        }
////    }
////}
////internal class Class1
////{
////}
