using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Extensions;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Common.Models;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Domain.Extensions;
using FluentValidation;
using MediatR;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Queries.SimularCotizacion;

public class SimularCotizacionQuery : IRequest<Result<CotizacionDto>>
{
    public int TipoCotizacion { get; set; }
    public int IdPlan { get; set; }
    public int IdAgencia { get; set; }
    public int IdPension { get; set; }
    public decimal MontoPrestamo { get; set; }
    public decimal CapacidadPagoInforme { get; set; }
    public decimal IngresosMensuales { get; set; }
    public decimal PorcentajePensionAlimentacion { get; set; }


    public int EsReestructura { get; set; }

    public string ContratosReestructura { get; set; }

}
public class SimularCotizacionQueryValidator : AbstractValidator<SimularCotizacionQuery>
{
    private readonly IPlanRepository _planRepository;
    private readonly IValidationService _validationService;

    public SimularCotizacionQueryValidator(IPlanRepository planRepository,IValidationService validationService)
    {
        this._planRepository = planRepository;
        this._validationService = validationService;
        RuleFor(x => x.TipoCotizacion)
            .RuleTipoCotizacion();

        RuleFor(x => x.IdPlan)
           .GreaterThanOrEqualTo(0)
           .WithMessage("El IdPlan no puede ser 0");

        RuleFor(x => x.IdPlan)
          .MustAsync(PlanExisteAsync)
          .WithMessage("El plan no existe")
          .DependentRules(() =>
          {
              RuleFor(x => x.IdPlan)
                  .MustAsync(PlanEstaVigenteAsync)
                  .WithMessage("El plan no está vigente");
          }).When(x => x.IdPlan > 0); 

        
        When(x => CotizadorConstants.TipoCotizacion.EsCapacidadDescuento(x.TipoCotizacion), () =>
        {
            RuleFor(x => x)
               .CustomAsync(ValidarCotizacionCapacidadDescuentoAsync);

        });
        When(x => CotizadorConstants.TipoCotizacion.EsMontoPension(x.TipoCotizacion), () =>
        {

        });

        RuleFor(x => x)
            .CustomAsync(async (model, context, ct) =>
            {
                var errores = await validationService.ValidarPlanAsync(model.IdPlan);
                AddErrorsToContext(errores, context);
            });

    }


    private async Task<bool> PlanExisteAsync(int idPlan, CancellationToken cancellationToken)
    {
        return await _planRepository.ExistsAsync(idPlan);
    }

    private async Task<bool> PlanEstaVigenteAsync(int idPlan, CancellationToken cancellationToken)
    {
        var plan = await _planRepository.GetByIdAsync(idPlan);
        return plan?.EstaVigente() ?? false;
    }


    private void AddErrorsToContext(Result result, ValidationContext<SimularCotizacionQuery> context)
    {
        foreach (var error in result.Errors)
        {
            context.AddFailure(error);
        }
    }

    private async Task ValidarCotizacionCapacidadDescuentoAsync(
        SimularCotizacionQuery query,
        ValidationContext<SimularCotizacionQuery> context,
        CancellationToken cancellationToken
    )
    {
        var plan = await _planRepository.GetByIdAsync(query.IdPlan);
        if (plan == null) return;

        // Usar el método de extensión con ResultadoValidacion
        var resultado = plan.ValidarCotizacionCapacidadDescuento(
            query.TipoCotizacion,
            query.PorcentajePensionAlimentacion,
            query.IngresosMensuales,
            query.CapacidadPagoInforme);

        if (!resultado.EsValido)
        {
            // Agregar el mensaje de error directamente
            context.AddFailure(resultado.Mensaje);
        }
    }
}