using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Saga;
using Anfx.Profuturo.Sofom.Application.Features.Contratos.Services;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Sagas;

public class StepReestructurarIMSS(IReestructuracionService reestructuraService) : ISagaStep<ConfirmarCotizacionContext>
{
    private readonly IReestructuracionService _reestructuraService = reestructuraService;

    public Task<Result> CompensateAsync(ConfirmarCotizacionContext context)
    {
        return Task.FromResult(Result.Success());
    }

    public async Task<Result> ExecuteAsync(ConfirmarCotizacionContext context)
    {
        var op = context.Opcion;
        var result = await _reestructuraService.IniciarReestructuracion(
            op.ContratosReestructura,
            CotizadorConstants.USUARIO_DEFAULT_ASESOR
        );
        if (result.IsSuccess)
        {
            context.IdCotizador = result.Value.IdCotizador;
            context.IdSolicitud = result.Value.IdSolicitud;
            return Result.SuccessWithMessage("StepReestructurarIMSS OK");
        }
        return Result.Error(new ErrorList(result.Errors));

    }
}
