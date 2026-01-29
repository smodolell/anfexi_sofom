using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Services;

public class SolicitudService(
    IUnitOfWork unitOfWork,
    ISolicitudRepository solicitudRepository,
    ICotizadorRepository cotizadorRepository,
    ISolicitudCotizadorRepository solicitudCotizadorRepository,
    ISolicitanteRepository solicitanteRepository,
    IFaseRepository faseRepository,
    ILogger<SolicitudService> logger
) : ISolicitudService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ISolicitudRepository _solicitudRepository = solicitudRepository;
    private readonly ICotizadorRepository _cotizadorRepository = cotizadorRepository;
    private readonly ISolicitudCotizadorRepository _solicitudCotizadorRepository = solicitudCotizadorRepository;
    private readonly ISolicitanteRepository _solicitanteRepository = solicitanteRepository;
    private readonly IFaseRepository _faseRepository = faseRepository;
    private readonly ILogger<SolicitudService> _logger = logger;

    public async Task<Result<int>> CreateSolicitudAsync(int idCotizador)
    {
        // Log de inicio del proceso
        _logger.LogInformation("Iniciando creación de solicitud para cotizador ID: {IdCotizador}", idCotizador);

        try
        {
            // Validar cotizador
            _logger.LogDebug("Buscando cotizador ID: {IdCotizador}", idCotizador);
            var cotizador = await _cotizadorRepository.GetByIdAsync(idCotizador);

            if (cotizador == null)
            {
                _logger.LogWarning("Cotizador no encontrado. ID: {IdCotizador}", idCotizador);
                return Result.Error($"No se encontró el cotizador con ID {idCotizador}");
            }

            _logger.LogInformation("Cotizador encontrado. ID: {IdCotizador}, Nombre: {NombreCliente}",
                cotizador.IdCotizador, cotizador.NombreCliente ?? "N/A");

            // Iniciar transacción
            _logger.LogDebug("Iniciando transacción para creación de solicitud");
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Crear solicitud
                _logger.LogDebug("Creando entidad de solicitud");
                var solicitud = new OT_Solicitud
                {
                    IdCotizador = idCotizador,
                    IdEstatusSolicitud = 1,
                    IdAsesor = CotizadorConstants.USUARIO_DEFAULT_ASESOR,
                    IdPersonaJuridica = 1,
                    EsImportada = false,
                    FechaAlta = DateTime.Now
                };

                var idSolicitud = await _solicitudRepository.AddAsync(solicitud);
                _logger.LogInformation("Solicitud creada exitosamente. ID: {IdSolicitud}", idSolicitud);

                // Crear relación cotizador-solicitud
                _logger.LogDebug("Creando relación cotizador-solicitud. Cotizador: {IdCotizador}, Solicitud: {IdSolicitud}",
                    cotizador.IdCotizador, idSolicitud);

                await _solicitudCotizadorRepository.AddAsync(cotizador.IdCotizador, idSolicitud);
                _logger.LogDebug("Relación cotizador-solicitud creada exitosamente");

                // Verificar y crear solicitante si no existe
                _logger.LogDebug("Verificando existencia de solicitante para solicitud ID: {IdSolicitud}", idSolicitud);
                var solicitante = await _solicitanteRepository.GetByIdSolicitudAsync(idSolicitud);

                if (solicitante == null)
                {
                    _logger.LogInformation("Solicitante no encontrado. Creando nuevo solicitante");

                    var nuevoSolicitante = new OT_Solicitante
                    {
                        Nombres_RazonSocial = "",
                        RFC = "",
                        FechaNacimiento = cotizador.FechaNacimiento ?? DateTime.Now.AddYears(-30),
                        IdPersonaJuridica = 0,
                        Email = ""
                    };

                    var idSolicitante = await _solicitanteRepository.AddAsync(nuevoSolicitante);
                    _logger.LogInformation("Solicitante creado exitosamente. ID: {IdSolicitante}", idSolicitante);

                    await _solicitudRepository.AsignarSolicitanteAsync(idSolicitud, idSolicitante);
                    _logger.LogDebug("Solicitante asignado a solicitud ID: {IdSolicitud}", idSolicitud);
                }
                else
                {
                    _logger.LogDebug("Solicitante existente encontrado. ID: {IdSolicitante}", solicitante.IdSolicitante);
                }

                // Guardar fase de solicitud
                _logger.LogDebug("Guardando fase SOL para solicitud ID: {IdSolicitud}", idSolicitud);
                await _faseRepository.SaveFaseSolicitudAsync(idSolicitud, "SOL", false);
                _logger.LogDebug("Fase SOL guardada exitosamente");

                // Commit transacción
                _logger.LogDebug("Confirmando transacción");
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation(
                    "✅ Proceso completado exitosamente. Solicitud creada: ID {IdSolicitud} para cotizador ID: {IdCotizador}",
                    idSolicitud, idCotizador);

                return Result.Created(solicitud.IdSolicitud);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ Error durante la creación de solicitud para cotizador ID: {IdCotizador}. Realizando rollback",
                    idCotizador);

                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogDebug("Rollback completado");

                // Puedes clasificar diferentes tipos de errores
                if (ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogCritical("Timeout en base de datos durante creación de solicitud");
                    return Result.CriticalError("Timeout en la operación. Por favor intente nuevamente.");
                }

                if (ex.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Intento de crear registro duplicado");
                    return Result.Error("Ya existe una solicitud para este cotizador.");
                }

                return Result.CriticalError($"Error al crear solicitud: {ex.Message}");
            }
        }
        finally
        {
            // Log de finalización (opcional, útil para métricas de tiempo)
            _logger.LogDebug("Finalizada ejecución de CreateSolicitudAsync para cotizador ID: {IdCotizador}", idCotizador);
        }
    }
}