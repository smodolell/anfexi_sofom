using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

public interface ITablaAmortizacionService
{
    Task<List<TablaAmortizaItemDto>> GetTablaAmortizacionAsync(
        int idPlan,
        int idPlazo,
        int idAgencia,
        int idPeriodicidad,
        decimal montoSolicitar);



    Task<Result> GuardarTablaAmortizacionAsync(
        int idCotizador,
        List<TablaAmortizaItemDto> tablaAmortizacionDto);


}
