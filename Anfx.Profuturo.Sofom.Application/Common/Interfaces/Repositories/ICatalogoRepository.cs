using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface ICatalogoRepository
{
    Task<SB_Periodicidad?> GetPeriodicidadByIdAsync(int idPeriodicidad, CancellationToken cancellationToken = default);
    Task<COT_Plazo?> GetPlazoByValueAsync(int plazo, CancellationToken cancellationToken = default);

    Task<bool> ExistePlazoAsync(int plazo);
    Task<bool> PlazoPerteneceAlPlanAsync(int plazo, int idPlan);


    Task<int> GetOrCreateColoniaIdAsync(
             string? colonia,
             string? municipio,
             string? estado,
             string? codigoPostal,
             string? ciudad,
             string? pais);

    Task<Banco?> GetBancoByNombreAndIdAgencia(string nombre, int? idAgencia );
    int? GetIdDelegacionIMMS(string dependenciaIMSS);
    int? GetIdCiaTelefonica(string ciaTelefonica);
}
