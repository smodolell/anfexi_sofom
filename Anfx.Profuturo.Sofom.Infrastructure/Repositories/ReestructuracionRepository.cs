using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories
{
    internal class ReestructuracionRepository(ApplicationDbContext dbContext) : IReestructuracionRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;


        public async Task<decimal> EjecutarSaldoLiquidacionAsync(int idContrato, DateTime fecha)
        {
            var sql = $"EXEC usp_SaldoLiquidacion @IdContrato = {{0}}, @Fecha = {{1}}";

            var saldo = await _dbContext.Database
                .SqlQueryRaw<decimal>(sql, idContrato, fecha.ToString("yyyy/MM/dd"))
                .FirstOrDefaultAsync();

            return saldo;
        }

        public Task<RC_Reestructuracion?> GetByIdAsync(int idReestructura)
        {
            return _dbContext.RC_Reestructuracion
                .SingleOrDefaultAsync(r => r.IdReestructuracion == idReestructura);
        }


        public async Task<ProcedimientoResult> EjecutarIniciarReestructuracionAsync(int idContrato)
        {
            var sql = $"EXEC usp_RC_IniciaReestructuracion @IdContrato = {idContrato}";

            var result = await _dbContext.Database
                .SqlQueryRaw<ProcedimientoResult>(sql)
                .FirstOrDefaultAsync();

            return result ?? new ProcedimientoResult { EsError = true, Mensaje = "Error ejecutando procedimiento" };
        }

        public async Task<ProcedimientoResult> EjecutarIniciarReestructuracionIMSSAsync(int idContrato)
        {
            var sql = $"EXEC usp_RC_IniciaReestructuracionIMSS @IdContrato = {idContrato}";

            var result = await _dbContext.Database
                .SqlQueryRaw<ProcedimientoResult>(sql)
                .FirstOrDefaultAsync();

            return result ?? new ProcedimientoResult { EsError = true, Mensaje = "Error ejecutando procedimiento" };
        }

        public async Task<RC_Reestructuracion?> GetLastByIdContratoAsync(int idContrato)
        {
            return await _dbContext.RC_Reestructuracion
                .Where(r => r.IdContrato == idContrato)
                .OrderByDescending(r => r.IdReestructuracion)
                .FirstOrDefaultAsync();
        }

        public async Task<decimal> CalcularSumaSaldoInsolutoAsync(List<int> idsReestructuracion)
        {
            return await _dbContext.RC_Reestructuracion
                .Where(r => idsReestructuracion.Contains(r.IdReestructuracion) && r.SaldoInsoluto.HasValue)
                .SumAsync(r => (r.SaldoInsoluto ?? 0));
        }



        public async Task<List<int>> GetIdsContratosByContratosAsync(List<string> contratos)
        {
            return await _dbContext.Contrato
                .Where(c => contratos.Contains(c.Contrato1))
                .Select(c => c.IdContrato)
                .ToListAsync();
        }

        public async Task UpdateAsync(RC_Reestructuracion reestructuracion)
        {
            _dbContext.RC_Reestructuracion.Update(reestructuracion);
        }
        public async Task UpdateBatchAsync(List<int> idsReestructuracion, int? idSolicitudNew)
        {
            var reestructuraciones = await _dbContext.RC_Reestructuracion
                .Where(r => idsReestructuracion.Contains(r.IdReestructuracion))
                .ToListAsync();

            foreach (var reestructuracion in reestructuraciones)
            {
                reestructuracion.IdSolicitudNew = idSolicitudNew;
                reestructuracion.Activo = false;
            }
        }

        public async Task<RC_Reestructuracion?> GetLastByIdSolicitudAsync(int idSolicitud)
        {
            return await _dbContext.RC_Reestructuracion
                .Include(i => i.RC_ProcesoHistorial)
                .Where(r => r.IdSolicitudNew == idSolicitud)
                .OrderByDescending(r => r.IdReestructuracion)
                .FirstOrDefaultAsync();
        }

        public async Task<RC_Reestructuracion?> GetByIdSolicitudAsync(int idSolicitud)
        {
            return await _dbContext.RC_Reestructuracion
                .Include(i => i.RC_ProcesoHistorial)
                .Where(r => r.IdSolicitudNew == idSolicitud)
                .OrderByDescending(r => r.IdReestructuracion)
                .FirstOrDefaultAsync();
        }

        public Task<RC_Proceso?> GetProcesoByClaveFase(string claveFase)
        {
            throw new NotImplementedException();
        }

        public Task<RC_ProcesoHistorial?> GetProcesoHistoricoByProceso(int idReestruturacion, int idProceso)
        {
            throw new NotImplementedException();
        }
    }
}
