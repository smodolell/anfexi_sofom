using Anfx.Profuturo.Sofom.Application.Common.Saga;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Sagas;

class StepGenerarCAT : ISagaStep<ConfirmarCotizacionContext>
{
    public Task<Result> CompensateAsync(ConfirmarCotizacionContext context)
    {
        throw new NotImplementedException();
    }
    public Task<Result> ExecuteAsync(ConfirmarCotizacionContext context)
    {
        throw new NotImplementedException();
    }
}