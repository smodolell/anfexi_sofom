using Anfx.Profuturo.Sofom.Application.Common.Saga;

namespace Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Steps;

public class ActualizarFaseStep : ISagaStep<CreateSolicitudContext>
{
    public Task<Result> CompensateAsync(CreateSolicitudContext context)
    {
        throw new NotImplementedException();
    }

    public Task<Result> ExecuteAsync(CreateSolicitudContext context)
    {
        throw new NotImplementedException();
    }
}
