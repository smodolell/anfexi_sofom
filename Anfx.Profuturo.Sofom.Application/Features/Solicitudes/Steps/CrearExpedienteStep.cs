using Anfx.Profuturo.Sofom.Application.Common.Saga;

namespace Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Steps;

public class CrearExpedienteStep : ISagaStep<CreateSolicitudContext>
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