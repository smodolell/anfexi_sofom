using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Services;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Steps;

class StepCrearCotizador(ICotizadorService cotizadorService) : ISagaStep<ConfirmarCotizacionContext>
{
    private readonly ICotizadorService _cotizadorService = cotizadorService;

    public Task<Result> CompensateAsync(ConfirmarCotizacionContext context)
    {
        return Task.FromResult(Result.Success());
    }

    public async Task<Result> ExecuteAsync(ConfirmarCotizacionContext context)
    {
        var result = await _cotizadorService.CreateCotizadorAsync(context.Opcion);

        if (result.IsSuccess)
        {
            context.IdCotizador = result.Value; 
            return Result.SuccessWithMessage("Cotizador Creado");
        }
        return Result.Error(new ErrorList(result.Errors));

    }
}
