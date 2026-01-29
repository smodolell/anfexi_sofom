using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

public class PlanRepository(ApplicationDbContext dbContext) : IPlanRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<bool> ExistsAsync(int idPlan, CancellationToken cancellationToken = default)
    {
        return await _dbContext.COT_Plan.AnyAsync(a => a.IdPlan == idPlan);

    }

    public async Task<COT_Plan?> GetByIdAsync(int idPlan, CancellationToken cancellationToken = default)
    {
        return await _dbContext.COT_Plan
            .Include(i => i.COT_PlanPlazo)
            .SingleOrDefaultAsync(r => r.IdPlan == idPlan, cancellationToken);
    }

    public async Task<int> GetIdPlanPensionesDefault()
    {
        var id = await _dbContext.Database.SqlQueryRaw<int>(
                $"SELECT TOP(1) cp.IdPlan AS Value FROM COT_Plan AS cp " +
                $"INNER JOIN COT_AgenciaPlan AS cap2 ON cap2.IdPlan = cp.IdPlan " +
                $"INNER JOIN COT_Agencia AS ca ON ca.IdAgencia = cap2.IdAgencia " +
                $"WHERE cp.Activo = 1 AND ca.Nombre = 'PENSIONES' AND cp.IdTipoCredito = 8" +
                $"ORDER BY cap2.IdPlan DESC"
            ).FirstOrDefaultAsync();

        return id;
    }

    public async Task<COT_Plan?> GetPlanByIdWithDetailAsync(int idPlan, CancellationToken cancellationToken = default)
    {
        return await _dbContext.COT_Plan
              .Include(i => i.COT_PlanPlazo)
                .ThenInclude(pp => pp.IdPlazoNavigation)
              .Include(i => i.COT_PlanComision)
                .ThenInclude(pp => pp.IdComisionNavigation)
              .Include(i => i.COT_PlanTasa)
                .ThenInclude(pp => pp.IdTasaNavigation)
              .SingleOrDefaultAsync(r => r.IdPlan == idPlan, cancellationToken);
    }

    public async Task<COT_Plan?> GetPlanDefault(CancellationToken cancellationToken = default)
    {
        return await _dbContext.COT_Plan
            .Include(i => i.COT_PlanPlazo)
            .FirstOrDefaultAsync(r => r.Activo);
    }

    public async Task<List<COT_PlanPlazo>> GetPlanPlazosByPlanIdAsync(int idPlan, CancellationToken cancellationToken = default)
    {
        return await _dbContext.COT_PlanPlazo
            .Where(pp => pp.IdPlan == idPlan)
            .ToListAsync(cancellationToken);
    }

    public decimal GetPorcentajePension(int idPlan, int tipoPension, bool tieneHijos)
    {
        var plan = _dbContext.COT_Plan
            .FirstOrDefault(p => p.IdPlan == idPlan);
        if (plan == null)
            throw new InvalidOperationException("Plan not found");

        return tipoPension switch
        {
            1 => tieneHijos ? plan.PH_Viudez ?? 0 : plan.Viudez ?? 0,
            2 => tieneHijos ? plan.PH_Invalidez ?? 0 : plan.Invalidez ?? 0,
            3 => tieneHijos ? plan.PH_ViudezOrfandad ?? 0 : plan.ViudezOrfandad ?? 0,
            4 => tieneHijos ? plan.PH_Vejez ?? 0 : plan.Vejez ?? 0,
            5 => plan.CesantíaEdadAvanzada ?? 0,
            6 => plan.RetiroAnticipado ?? 0,
            _ => 0
        };

    }

    public async Task<bool> IsPlanVigenteAsync(int idPlan, DateTime fechaReferencia)
    {
        var plan = await _dbContext.COT_Plan
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPlan == idPlan);

        if (plan == null || !plan.FechaVigenciaIni.HasValue || !plan.FechaVigenciaFin.HasValue)
            return false;

        return fechaReferencia >= plan.FechaVigenciaIni.Value.Date && fechaReferencia <= plan.FechaVigenciaFin.Value.Date;
    }



    public async Task<decimal> ObtenerMaximoPorcentajeComisionAsync(int idPlan)
    {
        var montoSeguro = await _dbContext.COT_PlanComision
            .Where(s => s.IdPlan == idPlan)
            .MaxAsync(w => w.IdComisionNavigation.Porcentaje);
        montoSeguro ??= 0.0m;
        montoSeguro = montoSeguro / 100.0m;

        return montoSeguro ?? 0;
    }
}
