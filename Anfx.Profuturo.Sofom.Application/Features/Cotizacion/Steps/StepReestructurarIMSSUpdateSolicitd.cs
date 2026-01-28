using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Contratos.Services;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Sagas;

public class StepReestructurarIMSSUpdateSolicitd(IReestructuracionService reestructuraService) : ISagaStep<ConfirmarCotizacionContext>
{
    private readonly IReestructuracionService _reestructuraService = reestructuraService;

    public async Task<Result> CompensateAsync(ConfirmarCotizacionContext context)
    {
        return await Task.FromResult(Result.Success());
    }

    public Task<Result> ExecuteAsync(ConfirmarCotizacionContext context)
    {
        var result = _reestructuraService.ReestructurarIMSSUpdateSolicitd(context.IdSolicitud, context.IdCotizador, context.Opcion);
        return result;
    }
}