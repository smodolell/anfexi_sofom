using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

public class TablaAmortizacionService : ITablaAmortizacionService
{
    private readonly ITablaAmortizacionRepository _repository;

    public TablaAmortizacionService(ITablaAmortizacionRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TablaAmortizaItemDto>> GenerarTablaAmortizacionAsync(
        int idPlan,
        int idPlazo,
        int idAgencia,
        int idPeriodicidad,
        decimal montoSolicitar)
    {
        return await _repository.GenerarTablaAmortizacionAsync(
            idPlan, idPlazo, idAgencia, idPeriodicidad, montoSolicitar);
    }
}