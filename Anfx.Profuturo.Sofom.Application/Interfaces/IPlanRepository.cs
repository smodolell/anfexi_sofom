using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface IPlanRepository
{
    Task<COT_Plan?> GetByIdAsync(int idPlan,CancellationToken cancellationToken = default);
    Task<COT_Plan?> GetPlanByIdWithDetailAsync(int idPlan,CancellationToken cancellationToken = default);
    Task<COT_Plan?> GetPlanDefault(CancellationToken cancellationToken = default);
    Task<List<COT_PlanPlazo>> GetPlanPlazosByPlanIdAsync(int idPlan, CancellationToken cancellationToken = default);
    public decimal GetPorcentajePension(int idPlan, int tipoPension, bool tieneHijos);

    Task<decimal> ObtenerMaximoPorcentajeComisionAsync(int idPlan);

}
