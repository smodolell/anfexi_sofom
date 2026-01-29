using Anfx.Profuturo.Sofom.Application.Common.Saga;

namespace Anfx.Profuturo.Sofom.Application.Features.Solicitudes.Steps;

public class GeneraUsuarioOneClicStep(IUsuarioRepository usuarioRepository) : ISagaStep<CreateSolicitudContext>
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;

    public async Task<Result> CompensateAsync(CreateSolicitudContext context)
    {
        return await Task.FromResult(Result.Success());
    }

    public async Task<Result> ExecuteAsync(CreateSolicitudContext context)
    {
        try
        {
            var model = context.Model;
            var usuario = await _usuarioRepository.GetByNumeroEmpleadoAsync(model.NumeroEmpleadoVendedor);
            if (usuario == null)
            {
                await _usuarioRepository.CreateOneClickUserAsync();
            }
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Error(ex.Message);
        }
        
    }
}
