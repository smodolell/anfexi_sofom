using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

public class CotizadorRepository(ApplicationDbContext dbContext) : ICotizadorRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<COT_Cotizador?> GetById(int id)
    {
        var cotizador = await _dbContext.COT_Cotizador
          .SingleOrDefaultAsync(r => r.IdCotizador == id);

        return cotizador;

    }

    public Task<COT_Cotizador?> GetById(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<COT_Cotizador?> GetByIdFolio(string folio)
    {
        var cotizador = await _dbContext.COT_Cotizador
            .Include(c => c.OT_Solicitud)
            .SingleOrDefaultAsync(r => r.Folio == folio);

        return cotizador;
    }
}
