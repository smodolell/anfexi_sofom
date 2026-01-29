using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using FluentValidation;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Validators;

public class OpcionCotizadorDtoValidator : AbstractValidator<CotizadorOpcionDto>
{
    private readonly IPlanRepository _planRepository;
    private readonly ICatalogoRepository _catalogoRepository;

    public OpcionCotizadorDtoValidator(IPlanRepository planRepository,ICatalogoRepository catalogoRepository)
    {
        _planRepository = planRepository;
        _catalogoRepository = catalogoRepository;

        // Validación 1: esReestructura solo puede ser 0 o 1
        RuleFor(x => x.EsReestructura)
              .Must(x => x == 0 || x == 1)
              .WithErrorCode("1000")
              .WithMessage("El valor de EsReestructura debe ser 0 o 1");


        // Validación 2: Si es reestructura, contratosReestructura es requerido
        RuleFor(x => x)
            .Must(x => x.EsReestructura != 1 || !string.IsNullOrEmpty(x.ContratosReestructura))
            .WithErrorCode("1001")
            .WithMessage("Cuando EsReestructura es 1, ContratosReestructura es requerido");

        // Validación 3: Plazo debe existir en la base de datos
        RuleFor(x => x.Plazo)
            .MustAsync(async (plazo, cancellationToken) =>
                await _catalogoRepository.ExistePlazoAsync(plazo))
            .WithErrorCode("1002")
            .WithMessage("El plazo especificado no existe");


        // Validación 4: Plazo debe estar asociado al plan
        RuleFor(x => x)
            .MustAsync(async (opcion, cancellationToken) =>
            {
                var plan = await _planRepository.GetByIdAsync(opcion.idPlan);
                if (plan == null) return false;

                return await _catalogoRepository.PlazoPerteneceAlPlanAsync(
                    opcion.Plazo, plan.IdPlan);
            })
            .WithErrorCode("1002")
            .WithMessage("El plazo no está disponible para este plan");

        // Validación 5: MontoPrestamo debe ser mayor a 0
        RuleFor(x => x.MontoPrestamo)
            .GreaterThan(0)
            .WithErrorCode("1003")
            .WithMessage("El monto del préstamo debe ser mayor a 0");


        // Validación 6: DescuentoMensual debe ser mayor a 0
        RuleFor(x => x.DescuentoMensual)
            .GreaterThan(0)
            .WithErrorCode("1007")
            .WithMessage("El descuento mensual debe ser mayor a 0");


        // Validación 7: Seguro según tipo de seguro del plan
        RuleFor(x => x)
            .MustAsync(async (opcion, cancellationToken) =>
            {
                var plan = await _planRepository.GetByIdAsync(opcion.idPlan);
                if (plan == null) return false;

                // Si el plan tiene tipo de seguro diferente a 3, 
                // entonces el porcentaje de seguro debe ser > 0
                if (plan.IdTipoSeguro != 3)
                {
                    return opcion.PorcentajeSeguro > 0;
                }

                return true;
            })
            .WithErrorCode("1006")
            .WithMessage("El porcentaje de seguro debe ser mayor a 0 para este tipo de plan");

    }
}