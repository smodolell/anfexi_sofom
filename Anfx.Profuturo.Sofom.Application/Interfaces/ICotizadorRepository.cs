using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface ICotizadorRepository
{

    Task<COT_Cotizador?> GetById(int id, CancellationToken cancellationToken = default);
    Task<COT_Cotizador?> GetByIdFolio(string folio);
}
