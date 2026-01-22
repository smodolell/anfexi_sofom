using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class ContratoRepository(ApplicationDbContext dbContext) : IContratoRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<decimal> GetTasaByContratos(List<string> contratos, CancellationToken cancellationToken = default)
    {

        var oUltimoContratoActivo = await _dbContext.Contrato
            .Where(r => contratos.Contains(r.Contrato1))
            .OrderByDescending(r => r.FecActivacion)
            .FirstOrDefaultAsync(cancellationToken);
        if (oUltimoContratoActivo == null) throw new Exception("EL ULTIMO CONTRATO ACTIVO NO EXISTE");

        return oUltimoContratoActivo.Tasa ?? 0;
    }
}
