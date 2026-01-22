using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Infrastructure.Persitence
{
    public partial interface IAppDbContextProcedures
    {
        Task<int> usp_ProcesaSaldoInsolutoAsync(int? idContrato, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<usp_SaldoLiquidacionResult>> usp_SaldoLiquidacionAsync(int? idContrato, DateTime? fecha, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
    }
}
