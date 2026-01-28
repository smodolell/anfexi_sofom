using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Sagas;

class StepGenerarTablaAmortizacion(ITablaAmortizacionService tablaAmortizacionService) : ISagaStep<ConfirmarCotizacionContext>
{
    private readonly ITablaAmortizacionService _tablaAmortizacionService = tablaAmortizacionService;

    public Task<Result> CompensateAsync(ConfirmarCotizacionContext context)
    {
        return Task.FromResult(Result.Success());
    }

    public async Task<Result> ExecuteAsync(ConfirmarCotizacionContext context)
    {
        var result = await _tablaAmortizacionService.GuardarTablaAmortizacionAsync(context.IdCotizador,context.Opcion.TablaAmortiza);

        if (result.IsSuccess)
        {
            return Result.SuccessWithMessage("Cotizador Creado");
        }
        return Result.Error(new ErrorList(result.Errors));
    }
}
