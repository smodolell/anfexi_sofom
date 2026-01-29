using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface ICotizadorRepository
{

    Task<COT_Cotizador?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<COT_Cotizador?> GetByFolioAsync(string folio);

    Task AddAsync(COT_Cotizador cotizador, CancellationToken cancellationToken = default);
    Task UpdateAsync(COT_Cotizador cotizador, CancellationToken cancellationToken = default);


}
