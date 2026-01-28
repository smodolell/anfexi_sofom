using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Helpers;
using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

public abstract class CalculadoraStrategyBase : ICalculadoraStrategy
{
    protected readonly IUnitOfWork _unitOfWork;
    protected readonly ICalculoHelper _calculoHelper;

    protected CalculadoraStrategyBase(IUnitOfWork unitOfWork, ICalculoHelper calculoHelper)
    {
        _unitOfWork = unitOfWork;
        _calculoHelper = calculoHelper;
    }

    public abstract bool AplicaPara(CalculoContextDto context);

    public abstract Task<CotizadorOpcionDto> GetOpcion(CalculoContextDto context);

    protected virtual async Task LoadData(CalculoContextDto context)
    {
        // Cargar plan
        var plan = await _unitOfWork.Planes.GetPlanByIdWithDetailAsync(context.IdPlan);
        
        if (plan == null)
            throw new InvalidOperationException($"No se encontró el plan con ID {context.IdPlan}");

        // Cargar comisión
        var comision = plan.COT_PlanComision
            .FirstOrDefault(r => r.IdPlazo== context.IdPlazo)?.IdComisionNavigation;

        // Cargar tasa
        var tasa = plan.COT_PlanTasa
            .FirstOrDefault(r => r.IdPlazo == context.IdPlazo)?.IdTasaNavigation;

        // Cargar plazo
        var plazo = plan.COT_PlanPlazo
            .FirstOrDefault(r => r.IdPlazo == context.IdPlazo)?.IdPlazoNavigation;

        // Cargar periodicidad
        var periodicidad = await _unitOfWork.Catalogos.GetPeriodicidadByIdAsync
            (context.IdPeriodicidad);

        if (plazo == null)
            throw new InvalidOperationException($"No se encontró plazo con ID {context.IdPlazo} para el plan {context.IdPlan}");

        if (tasa == null)
            throw new InvalidOperationException($"No se encontró tasa para el plazo {context.IdPlazo}");

        if (periodicidad == null)
            throw new InvalidOperationException($"No se encontró periodicidad con ID {context.IdPeriodicidad}");

        // Asignar al contexto
        context.Plan = plan;
        context.Plazo = plazo;
        context.Tasa = tasa;
        context.Comision = comision;
        context.Periodicidad = periodicidad;


        context.ValorTasa = tasa.Valor ?? 0;

        if (context.EsReestructura)
        {
            var contratos = context.ContratosReestructura.Split('_').ToList();
            context.ValorTasa = await _unitOfWork.Contratos.GetTasaByContratos(contratos);
        }

        

        // Asignar valores calculados
        context.InteresAnualIVA = _calculoHelper.CalcularTasaConIVA(context.ValorTasa); ;
        context.PorcentajeSeguro = comision?.Porcentaje ?? 0;

        context.PorcentajePencion = _unitOfWork.Planes.GetPorcentajePension(
            context.IdPlan,
            context.IdPension,
            context.TienePensionHijos);
    }

    protected CotizadorOpcionDto ConstruirOpcionBase(CalculoContextDto context, decimal montoPrestamo, decimal descuentoMensual)
    {
        return new CotizadorOpcionDto
        {
            idPlan = context.IdPlan,
            Plazo = context.Plazo?.Plazo ?? 0,
            MontoPrestamo = montoPrestamo,
            Seguro = 0, // Se calculará después
            PorcentajeSeguro = context.PorcentajeSeguro,
            DescuentoMensual = descuentoMensual,
            Tasa = context.ValorTasa,
            FolioConfirmacion = context.FolioConfirmacion ?? "0",
            EsReestructura = context.EsReestructura ? 1 : 0,
            ContratosReestructura = context.ContratosReestructura ?? ""
        };
    }
}