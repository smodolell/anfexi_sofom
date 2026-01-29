namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;

public interface IValidationService
{

    Task<Result> ValidarPlanAsync(int idPlan);
    Task<Result> ValidarEdadAsync(
        DateTime fechaNacimiento,
        int edadMaximaPermitida);
    Task<Result> ValidarIngresos(decimal ingresos);
    Task<Result> ValidarFechaNacimiento(string fechaNacimientoStr);
    Task<Result> ValidarReestructura(int esReestructura, string contratos);
}

public class ValidationService
{

}