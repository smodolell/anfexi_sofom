using FluentValidation;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

public class CotizadorOpcionDtoValidator : AbstractValidator<CotizadorOpcionDto>
{

    public CotizadorOpcionDtoValidator()
    {
        RuleFor(x => x.EsReestructura)
            .Must(x => x == 0 || x == 1)
            .WithMessage("El valor de esReestructura debe ser 0 o 1.");


        When(x => x.EsReestructura == 1, () =>
        {
            RuleFor(x => x.ContratosReestructura)
                .NotEmpty()
                .WithMessage("Cuando esReestructura es 1, contratosReestructura es requerido.");
        });

    }

}