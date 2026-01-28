using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Services;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Sagas;

class StepCrearSolicitud(ISolicitudService solicitudService) : ISagaStep<ConfirmarCotizacionContext>
{
    private readonly ISolicitudService _solicitudService = solicitudService;

    public Task<Result> CompensateAsync(ConfirmarCotizacionContext context)
    {
        return Task.FromResult(Result.Success());
    }

    public async Task<Result> ExecuteAsync(ConfirmarCotizacionContext context)
    {
        var result = await _solicitudService.CreateSolicitudAsync(context.IdCotizador);
        if (result.IsSuccess)
        {
            context.IdSolicitud = result.Value;
            return Result.SuccessWithMessage("Solicitud Creadad");
        }
        else
        {
            return Result.Error();
        }
    }
}
