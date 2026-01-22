using Anfx.Profuturo.Sofom.Application.Common.Models;
using Anfx.Profuturo.Sofom.Application.Common.Services;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Coordinators;
using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Domain.Entities;
using System;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Queries.SimularCotizacion;

public class SimularCotizacionQueryHandler : IRequestHandler<SimularCotizacionQuery, CotizacionDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly CotizacionCoordinator _coordinator;
    private readonly IServicioBase _servicioBase;

    public SimularCotizacionQueryHandler(IUnitOfWork unitOfWork, CotizacionCoordinator coordinator, IServicioBase servicioBase)
    {
        _unitOfWork = unitOfWork;
        this._coordinator = coordinator;
        _servicioBase = servicioBase;
    }

    public async Task<CotizacionDto> Handle(SimularCotizacionQuery request, CancellationToken cancellationToken)
    {
        var model = new CotizacionDto();

        try
        {
            //model.Errores = await _cotizacionCalculator.VerificarCotizador(model);
            //if (model.Errores.Count > 0)
            //{
            //    return model;
            //}


            var plan = await _unitOfWork.Planes.GetPlanByIdAsync(request.IdPlan, cancellationToken);
            plan ??= await _unitOfWork.Planes.GetPlanDefault();


            var planPazos = await _unitOfWork.Planes.GetPlanPlazosByPlanIdAsync(request.IdPlan, cancellationToken);

            model.Opciones = new List<OpcionCotizadorDto>();

            foreach (var planPlazo in planPazos)
            {

                var opcion = await CalcularOpcionParaPlazo(request, planPlazo);
                model.Opciones.Add(opcion);
            }

        }
        catch (Exception e)
        {
            var error = "Buscar: " + e.Message;
            model.Errores = _servicioBase.ConsultaErrores(CatalogoError.ERROR_TIEMPOEJECUCION);
        }

        return model;
    }

    private async Task<OpcionCotizadorDto?> CalcularOpcionParaPlazo(SimularCotizacionQuery query,COT_PlanPlazo planPlazo)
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
