using FluentValidation;

namespace Anfx.Profuturo.Sofom.Application.Common.Extensions;

public static class CotizadorValidationExtensions
{

    public static IRuleBuilderOptions<T, int> RuleTipoCotizacion<T>(
      this IRuleBuilder<T, int> ruleBuilder)
    {
        return ruleBuilder
            .Must(tipo => tipo == 1 || tipo == 2 || tipo == 3 || tipo == 4)
            .WithMessage("El tipo de cotización debe ser 1 o 2 o 3 o 3 ");
    }
}
