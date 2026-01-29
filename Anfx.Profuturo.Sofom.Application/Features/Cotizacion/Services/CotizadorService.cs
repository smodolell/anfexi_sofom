using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Utils;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

public class CotizadorService(
    IUnitOfWork unitOfWork,
    IConsecutivoService consecutivoService,
    IFolioService _folioService,
    ICotizadorRepository cotizadorRepository,
    IPlanRepository planRepository,
    ICatalogoRepository catalogoRepository

) : ICotizadorService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IConsecutivoService _consecutivoService = consecutivoService;
    private readonly IFolioService _folioService = _folioService;
    private readonly ICotizadorRepository _cotizadorRepository = cotizadorRepository;
    private readonly IPlanRepository _planRepository = planRepository;
    private readonly ICatalogoRepository _catalogoRepository = catalogoRepository;

    public async Task<Result> CalcularCAT(int idCotizador)
    {
        try
        {
            var cotizador = await _cotizadorRepository.GetByIdAsync(idCotizador);
            if (cotizador == null)
                return Result.Error("Cotizador no encontrado");

            // 1. Preparar montos de la tabla de amortización
            // ⚠️ CUIDADO: La clase CAT espera un array de tamaño NoPagos
            var tablaAmortizacion = cotizador.COT_TablaAmortiza.ToList();
            var montos = new decimal[Convert.ToInt32(cotizador.NumeroPagosFijos)];

            for (int i = 0; i < montos.Length && i < tablaAmortizacion.Count; i++)
            {
                montos[i] = tablaAmortizacion[i].Total ?? 0;
            }

            // 2. Calcular CAT usando la clase CAT
            var calculadorCAT = new CAT(
                cotizador.MontoSolicitar,
                 0, // ⚠️ ¿Siempre es 0? Revisar negocio
                Convert.ToInt32(cotizador.NumeroPagosFijos),
                montos,
                cotizador.FrecuenciaPago ?? 3
            );

            // 3. Obtener resultado
            var catCalculado = calculadorCAT.CalculaCAT();

            if (catCalculado < 0) // La clase retorna -1.00 en caso de error
            {
                return Result.Error("No se pudo calcular el CAT");
            }

            // 4. Guardar resultados (convertir a porcentaje y redondear)
            var catPorcentaje = Math.Round((decimal)catCalculado * 100, 1);

            await _unitOfWork.BeginTransactionAsync();


            cotizador.CAT = catPorcentaje;
            cotizador.CalculoCAT = catPorcentaje;

            // 5. Actualizar en repositorio
            await _cotizadorRepository.UpdateAsync(cotizador);

            await _unitOfWork.CommitTransactionAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Error($"Error al calcular CAT: {ex.Message}");
        }
    }

    public async Task<Result<int>> CreateCotizadorAsync(CotizadorOpcionDto dto)
    {
        var plan = await _planRepository.GetByIdAsync(dto.idPlan);
        if (plan == null) return Result.NotFound("Plan no exixte");

        var plazo = await _catalogoRepository.GetPlazoByValueAsync(dto.Plazo);
        if (plazo == null) return Result.NotFound("Plazo no encotrado");

        var consecutivo = await _consecutivoService.ObtenerSiguienteConsecutivoAsync("COT_Cotizador");
        if (!consecutivo.Success) return Result.NotFound("Consecutivo error");

        var idCotizador = consecutivo.ConsecutivoGenerado;


        await _unitOfWork.BeginTransactionAsync();

        try

        {
            int idTasa = 0;
            var fechahoy = Convert.ToDateTime(DateTime.Now.ToString("d"));
            var FechaSimulacion = DateTime.Now;

            var itemDb = new COT_Cotizador
            {
                IdCotizador = idCotizador,
                Folio = dto.FolioConfirmacion,
                IdAgencia = CotizadorConstants.ID_AGENCIA_PENSIONES,
                IdPersonaJuridica = 1,
                IdPlan = plan.IdPlan,
                FechaNacimiento = DateTime.Now,
                FechaSimulacion = FechaSimulacion,
                DescuentosFijosMensual = dto.DescuentoMensual,
                SueldoDisponible = 0,
                MontoSolicitar = dto.MontoPrestamo,
                FrecuenciaPago = CotizadorConstants.ID_PERIODICIDAD_MENSUAL,
                IdPlazo = plazo.IdPlazo,
                IdTipoCotizacion = 1,
                IdTasa = idTasa,
                Tasa = dto.Tasa,
                MontoPension = 0,
                MontoPrestamo = dto.MontoPrestamo,
                MontoQDeceaPagar = 0,
                IdTipoPension = 1,
                PrestamoVoz = false,
                IdTipoSeguro = plan.IdTipoSeguro,
                SeguroGastosFunerarios = false,
                Seguro = dto.Seguro,
                PorcentajeSeguro = dto.PorcentajeSeguro,
                CapacidadPagoInforme = dto.DescuentoMensual,
                NumeroPagosFijos = dto.Plazo,
                PagoFijoTotalAproximado = dto.DescuentoMensual,
                PagoFijoTotalAproximadoMensual = dto.DescuentoMensual,
                SuapSipre = dto.FolioConfirmacion,
                EsOneClick = true
            };

            itemDb.Folio = await _folioService.GenerarFolioAsync(itemDb.IdCotizador, itemDb.IdAgencia ?? 0);

            await _cotizadorRepository.AddAsync(itemDb);



            await _unitOfWork.CommitTransactionAsync();

            return Result.Success(itemDb.IdCotizador);
        }
        catch (Exception ex)
        {

            await _unitOfWork.RollbackTransactionAsync();
            return Result.CriticalError(ex.Message);
        }


    }
}