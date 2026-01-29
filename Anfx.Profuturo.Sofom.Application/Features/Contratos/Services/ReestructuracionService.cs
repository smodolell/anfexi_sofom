using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;
using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Features.Contratos.Services;

public class ReestructuracionService(
    IUnitOfWork unitOfWork,
    ISolicitudRepository solicitudRepository,
    ICotizadorRepository cotizadorRepository,
    IPlanRepository planRepository,
    IContratoRepository contratoRepository,
    IReestructuracionRepository reestructuracionRepository,
    IFolioService folioService,
    ICatalogoRepository catalogoRepository,
    ILogger<ReestructuracionService> logger
) : IReestructuracionService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ISolicitudRepository _solicitudRepository = solicitudRepository;
    private readonly ICotizadorRepository _cotizadorRepository = cotizadorRepository;
    private readonly IPlanRepository _planRepository = planRepository;
    private readonly IContratoRepository _contratoRepository = contratoRepository;
    private readonly IReestructuracionRepository _reestructuracionRepository = reestructuracionRepository;
    private readonly IFolioService _folioService = folioService;
    private readonly ICatalogoRepository _catalogoRepository = catalogoRepository;
    private readonly ILogger<ReestructuracionService> _logger = logger;


    public async Task<Result<ReestructuracionResult>> IniciarReestructuracion(string contratos, int idAsesor)
    {

        var listaContratos = contratos.Split('_')
            .Where(c => !string.IsNullOrEmpty(c))
            .ToList();

        if (!listaContratos.Any())
        {
            _logger.LogWarning("⚠️ No se recibieron contratos válidos");
            return Result.Error("No se recibieron contratos válidos");
        }
        _logger.LogDebug("📋 Contratos a procesar: {Count}", listaContratos.Count);

        var (listaIdRees, idSolicitud) = await EjecutarSpsConCommitPropioAsync(contratos);


        if (idSolicitud == 0)
            return Result.Error("asdasdas");


        await _unitOfWork.BeginTransactionAsync();
        try
        {
            _logger.LogInformation("✅ Todos los contratos procesados correctamente");

            var idc = listaIdRees.LastOrDefault();

            _logger.LogDebug("Buscando última reestructuración del contrato ID: {IdContrato}", idc);

            var solReestructurado = await _reestructuracionRepository
                .GetLastByIdContratoAsync(idc);

            if (solReestructurado == null)
            {
                _logger.LogError("No se encontró reestructuración para el último contrato");
                return Result.Error("No se encontró reestructuración para el último contrato");
            }

            _logger.LogDebug("Reestructuración encontrada: ID {IdReestructuracion}",
                solReestructurado.IdReestructuracion);

            // 4. Actualizar reestructuraciones intermedias (copia exacta del ciclo)
            _logger.LogDebug("🔄 Actualizando {Count} reestructuraciones intermedias", listaIdRees.Count);

            await _reestructuracionRepository
                .UpdateBatchAsync(listaIdRees, solReestructurado.IdSolicitudNew);

            // 5. Calcular sumatorias (copia exacta del ciclo)
            decimal sumaCapitalLiberar = 0;
            decimal sumaSaldoInsoluto = 0;
            decimal sumaNewCapital = 0;

            _logger.LogDebug("🧮 Calculando sumatorias para {Count} reestructuraciones", listaIdRees.Count);

            foreach (var item in listaIdRees)
            {
                var data = await _reestructuracionRepository.GetByIdAsync(item);

                if (data != null)
                {
                    // Calcular saldo insoluto (línea original exacta)
                    var saldoInsolutotemp = await _reestructuracionRepository
                        .EjecutarSaldoLiquidacionAsync(data.IdContrato, DateTime.Now);

                    data.SaldoInsoluto = saldoInsolutotemp;
                    await _reestructuracionRepository.UpdateAsync(data);

                    // Acumular (copia exacta)
                    sumaCapitalLiberar += data.CapitalALibrerar ?? 0;
                    sumaSaldoInsoluto += data.SaldoInsoluto ?? 0;
                    sumaNewCapital += data.CapitalNew;

                    _logger.LogDebug("📊 Acumulado - Reestructuración {Id}: CapitalLiberar={CapitalLiberar}, Saldo={Saldo}, CapitalNew={CapitalNew}",
                        item, data.CapitalALibrerar, data.SaldoInsoluto, data.CapitalNew);
                }
            }

            _logger.LogDebug("📈 Sumatorias finales: CapitalLiberar={SumaCapitalLiberar}, SaldoInsoluto={SumaSaldo}, CapitalNew={SumaCapitalNew}",
                sumaCapitalLiberar, sumaSaldoInsoluto, sumaNewCapital);

            // 6. Obtener ID de solicitud (copia exacta)
            idSolicitud = solReestructurado.IdSolicitudNew ?? 0;
            _logger.LogInformation("📋 ID Solicitud obtenido: {IdSolicitud}", idSolicitud);

            // 7. Obtener entidades relacionadas
            var solicitud = await _solicitudRepository.GetByIdAsync(idSolicitud);
            if (solicitud == null)
            {
                _logger.LogError("Solicitud {IdSolicitud} no encontrada", idSolicitud);
                return Result.Error($"Solicitud {idSolicitud} no encontrada");
            }



            var cotizador = await _cotizadorRepository.GetByIdAsync(solicitud.IdCotizador);
            if (cotizador == null)
            {
                _logger.LogDebug("Cotizador no encotrado: {IdCotizador}", solicitud.IdCotizador);
                return Result.Error($"Cotizador no encotrado:{solicitud.IdCotizador} no encontrado");
            }

            var contrato = await _contratoRepository.GetByIdAsync(solReestructurado.IdContrato);
            if (contrato == null)
            {
                _logger.LogError("Contrato {IdContrato} no encontrado", solReestructurado.IdContrato);
                return Result.Error($"Contrato {solReestructurado.IdContrato} no encontrado");
            }
            var planId = cotizador.IdPlan;
            var plan = planId > 0 ? await _planRepository.GetByIdAsync(planId) : null;
            if (plan == null)
            {
                _logger.LogError("Plan IdPlan {planId} no encontrado", planId);
                return Result.Error($"Plan IdPlan: {planId} no encontrado");
            }


            var saldoInsoluto = await _reestructuracionRepository
                .EjecutarSaldoLiquidacionAsync(idc, DateTime.Now);

            _logger.LogDebug("Saldo último contrato: {SaldoInsoluto}", saldoInsoluto);

            solReestructurado.SaldoInsoluto = saldoInsoluto + sumaSaldoInsoluto;
            solReestructurado.CapitalNew = (solReestructurado.CapitalNew) + sumaNewCapital;

            await _reestructuracionRepository.UpdateAsync(solReestructurado);

            _logger.LogDebug("📝 Reestructuración actualizada: SaldoTotal={SaldoTotal}, CapitalNew={CapitalNew}",
                solReestructurado.SaldoInsoluto, solReestructurado.CapitalNew);

            _logger.LogDebug("Actualizando cotizador ID: {IdCotizador}", cotizador.IdCotizador);

            // Calcular monto seguro (copia exacta)
            var maxPorcentaje = await _planRepository
                .ObtenerMaximoPorcentajeComisionAsync(plan.IdPlan);

            var montoSeguro = contrato.SaldoInsoluto * (maxPorcentaje / 100);

            // Actualizar montos (copia exacta)
            cotizador.MontoPrestamo = (solReestructurado.SaldoInsoluto ?? 0) +
                (plan.MontoReestructura ?? 0) + (montoSeguro ?? 0);


            // Generar folio (reemplazo de GetFolio)
            cotizador.Folio = await _folioService.GenerarFolioAsync(cotizador.IdCotizador, cotizador.IdAgencia ?? 0);

            await _cotizadorRepository.UpdateAsync(cotizador);

            _logger.LogDebug("📊 Cotizador actualizado: MontoPrestamo2={MontoPrestamo2}, Folio={Folio}",
                cotizador.MontoPrestamo, cotizador.Folio);

            // 12. Asignar asesor a la solicitud (copia exacta)
            solicitud.IdAsesor = idAsesor;
            await _solicitudRepository.UpdateAsync(solicitud);

            _logger.LogDebug("👤 Asesor {IdAsesor} asignado a solicitud", idAsesor);

            // 13. Commit de la transacción
            await _unitOfWork.CommitTransactionAsync();


            return Result.Success(new ReestructuracionResult(
                solicitud.IdSolicitud,
                cotizador.IdCotizador,
                cotizador.Folio)
            );

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error en confirmación de cotización");
            return Result.Error(ex.Message);

        }
    }

    public async Task<Result> ReestructurarIMSSUpdateSolicitd(int idSolicitud, int idCotizador, CotizadorOpcionDto opcion)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {

            var solicitud = await solicitudRepository.GetByIdAsync(idSolicitud);
            //  var cotizador = await _cotizadorRepository.GetByIdAsync(idCotizador);
            var rees = await _reestructuracionRepository.GetLastByIdSolicitudAsync(idSolicitud);

            if (solicitud == null) return Result.Error("NO se encontro solicitud");
            if (rees == null) return Result.Error("NO se encontro reestructura");

            solicitud.IdEstatusSolicitud = 1;
            solicitud.IdPersonaJuridica = 1;
            solicitud.FechaFirmaContrato = DateTime.Now;
            solicitud.FechaPrimeraRenta = DateTime.Now;
            solicitud.IdAsesor = CotizadorConstants.USUARIO_DEFAULT_ASESOR_REESTRUCTURA;
            solicitud.Reestructurado = true;
            solicitud.Activo = true;
            solicitud.FechaAlta = DateTime.Now;
            solicitud.EsImportada = false;

            await _solicitudRepository.UpdateAsync(solicitud);




            var plazo = await _catalogoRepository.GetPlazoByValueAsync(opcion.Plazo);
            if (plazo == null) return Result.Error("NO se encontro Plazo");

            var contrato = await _contratoRepository.GetByIdAsync(rees.IdContrato);
            if (contrato == null) return Result.Error("NO se encontro contrato");

            rees.IdPlanNew = 1;
            rees.IdPlazo = plazo.IdPlazo;
            rees.PlazoNew = opcion.Plazo;
            rees.TasaNew = contrato.Tasa ?? 0;
            rees.PagoFijoTotalAproximado = opcion.DescuentoMensual;

            await _reestructuracionRepository.UpdateAsync(rees);

            await _unitOfWork.CommitTransactionAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Result.Error(ex.Message);
        }

    }

    private async Task<(List<int> listaIdRees, int idSolicitud)> EjecutarSpsConCommitPropioAsync(string contratos)
    {
        // COPIA EXACTA de tu lógica de SPs
        var listaContratos = contratos.Split('_').ToList();
        var idsContratos = await _reestructuracionRepository.GetIdsContratosByContratosAsync(listaContratos);

        var band = true;
        var listaIdRees = new List<int>();
        var esError = false;

        for (int i = 0; i < idsContratos.Count; i++)
        {
            var idContrato = idsContratos[i];

            if (i == idsContratos.Count - 1)
            {
                var result = await _reestructuracionRepository
                    .EjecutarIniciarReestructuracionAsync(idContrato);

                if (result != null)
                {
                    esError = result.EsError;
                }
                break;
            }

            if (idContrato != 0)
            {
                var result = await _reestructuracionRepository
                    .EjecutarIniciarReestructuracionIMSSAsync(idContrato);

                listaIdRees.Add(result.IdReestructuraActual ?? 0);

                if (result == null || result.EsError)
                {
                    band = false;
                    break;
                }
            }
        }

        if (!band || esError)
            return (new List<int>(), 0);

        // Obtener ID de solicitud creada por el último SP
        var idc = idsContratos.LastOrDefault();
        var solReestructurado = await _reestructuracionRepository
            .GetLastByIdContratoAsync(idc);

        return (listaIdRees, solReestructurado?.IdSolicitudNew ?? 0);
    }
}
