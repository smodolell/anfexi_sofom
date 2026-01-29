using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

public class TablaAmortizacionService(
    ICotizadorRepository cotizadorRepository,
    ITablaAmortizacionRepository tablaAmortizacionRepository
) : ITablaAmortizacionService
{
    private readonly ICotizadorRepository _cotizadorRepository = cotizadorRepository;
    private readonly ITablaAmortizacionRepository _tablaAmortizacionRepository = tablaAmortizacionRepository;




    public async Task<List<TablaAmortizaItemDto>> GetTablaAmortizacionAsync(
        int idPlan,
        int idPlazo,
        int idAgencia,
        int idPeriodicidad,
        decimal montoSolicitar)
    {
        return await _tablaAmortizacionRepository.GenerarTablaAmortizacionAsync(
            idPlan, idPlazo, idAgencia, idPeriodicidad, montoSolicitar);
    }

    public async Task<Result> GuardarTablaAmortizacionAsync(int idCotizador, List<TablaAmortizaItemDto> tablaAmortizacion)
    {
        try
        {
            await _tablaAmortizacionRepository.GuardarTablaAmortizacionAsync(idCotizador, tablaAmortizacion);

            return Result.SuccessWithMessage("okas");
        }
        catch (Exception ex)
        {

            return Result.Error(ex.Message);
        }
    }
}