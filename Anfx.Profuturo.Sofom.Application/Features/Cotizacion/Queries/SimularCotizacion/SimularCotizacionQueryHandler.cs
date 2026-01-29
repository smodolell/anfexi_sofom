using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Common.Models;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Coordinators;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Ardalis.Result.FluentValidation;
using FluentValidation;
using System;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Queries.SimularCotizacion;

public class SimularCotizacionQueryHandler(
    IUnitOfWork unitOfWork,
    IPlanRepository planRepository,
    CotizacionCoordinator _coordinator,
    IValidator<SimularCotizacionQuery> validator,
    IServicioBase _servicioBase
) : IRequestHandler<SimularCotizacionQuery, Result<CotizacionDto>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IPlanRepository _planRepository = planRepository;
    private readonly CotizacionCoordinator coordinator = _coordinator;
    private readonly IValidator<SimularCotizacionQuery> _validator = validator;
    private readonly IServicioBase servicioBase = _servicioBase;

    public async Task<Result<CotizacionDto>> Handle(SimularCotizacionQuery request, CancellationToken cancellationToken)
    {

        if (request.IdPlan == 0)
        {
            request.IdPlan = await _planRepository.GetIdPlanPensionesDefault();
        }

        var validateResult = await _validator.ValidateAsync(request);
        if (!validateResult.IsValid)
        {
            return Result.Invalid(validateResult.AsErrors());
        }

        



        var model = new CotizacionDto();

        try
        {
           

            var planPazos = await _planRepository.GetPlanPlazosByPlanIdAsync(request.IdPlan, cancellationToken);

            model.Opciones = new List<CotizadorOpcionDto>();

            foreach (var planPlazo in planPazos)
            {

                var opcion = await CalcularOpcionParaPlazo(request, planPlazo);
                if(opcion == null) continue;
                model.Opciones.Add(opcion);
            }

        }
        catch (Exception e)
        {
            return Result.CriticalError(e.Message);
        }

        return model;
    }

    private async Task<CotizadorOpcionDto?> CalcularOpcionParaPlazo(SimularCotizacionQuery query, COT_PlanPlazo planPlazo)
    {


        var context = new CalculoContextDto
        {
            TipoCotizacion = query.TipoCotizacion,
            IdAgencia = query.IdAgencia,
            IdPlan = planPlazo.IdPlan,
            IdPlazo = planPlazo.IdPlazo,
            IdPension = query.IdPension,
            MontoPrestamo = query.MontoPrestamo,
            CapacidadPagoInforme = query.CapacidadPagoInforme,
        };


        return await _coordinator.CalcularOpcion(context);


    }
}
