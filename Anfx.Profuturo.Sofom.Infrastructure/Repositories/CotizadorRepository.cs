using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

public class CotizadorRepository(ApplicationDbContext dbContext) : ICotizadorRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task AddAsync(COT_Cotizador cotizador, CancellationToken cancellationToken = default)
    {
        await _dbContext.COT_Cotizador.AddAsync(cotizador, cancellationToken);
    }



    public async Task<COT_Cotizador?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var cotizador = await _dbContext.COT_Cotizador
            .Include(i => i.COT_TablaAmortiza)
            .SingleOrDefaultAsync(r => r.IdCotizador == id);

        return cotizador;
    }

    public async Task<COT_Cotizador?> GetByFolioAsync(string folio)
    {
        var cotizador = await _dbContext.COT_Cotizador
            .Include(c => c.OT_Solicitud)
            .SingleOrDefaultAsync(r => r.Folio == folio);

        return cotizador;
    }


    public async Task UpdateAsync(COT_Cotizador cotizador, CancellationToken cancellationToken = default)
    {
        _dbContext.COT_Cotizador.Update(cotizador);

        await Task.CompletedTask;
    }

}
