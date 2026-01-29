using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class ContratoRepository(ApplicationDbContext dbContext) : IContratoRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Contrato?> GetByClaveContrato(string contrato)
    {
        return await _dbContext.Contrato
            .AsNoTracking()
            .SingleOrDefaultAsync(r => r.Contrato1.Equals(contrato));
    }

    public async Task<Contrato?> GetByIdAsync(int idContrato)
    {
        return await _dbContext.Contrato
            .AsNoTracking()
            .SingleOrDefaultAsync(r => r.IdContrato== idContrato);
    }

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
