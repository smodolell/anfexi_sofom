using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface IContratoRepository
{
    /// <summary>
    /// Retorna la tasa de ultimo contrato asociada a los contratos proporcionados
    /// </summary>
    /// <param name="contratos"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<decimal> GetTasaByContratos(List<string> contratos, CancellationToken cancellationToken = default);

    Task<Contrato?> GetByIdAsync(int idContrato);
    Task<Contrato?> GetByClaveContrato(string contrato);

}