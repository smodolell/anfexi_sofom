using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class CatalogoRepository(ApplicationDbContext dbContext, ILogger<CatalogoRepository> logger) : ICatalogoRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly ILogger<CatalogoRepository> _logger = logger;

    public async Task<bool> ExistePlazoAsync(int plazo)
    {
        return await _dbContext.COT_Plazo.AnyAsync(p => p.Plazo == plazo);
    }

    public async Task<Banco?> GetBancoByNombreAndIdAgencia(string nombre, int? idAgencia)
    {
        return await _dbContext.Banco.FirstOrDefaultAsync(r => r.Banco1 == nombre && (idAgencia != null && r.IdAgencia == idAgencia));
    }

    public int? GetIdCiaTelefonica(string ciaTelefonica)
    {
        return _dbContext.Database.SqlQuery<int?>($" SELECT IdCiaTelefonica FROM CompaniaTelefonica WHERE Descripcion='{ciaTelefonica}'").FirstOrDefault();
    }

    public int? GetIdDelegacionIMMS(string dependenciaIMSS)
    {
        return _dbContext.Database.SqlQuery<int?>($" SELECT CLAVE FROM dbo.OT_DelegacionIMMS WHERE Delegacion='{dependenciaIMSS}'").FirstOrDefault();
    }

    public async Task<int> GetOrCreateColoniaIdAsync(
           string? colonia,
           string? municipio,
           string? estado,
           string? codigoPostal,
           string? ciudad,
           string? pais)
    {
        try
        {
            _logger.LogInformation("Buscando/creando colonia: {@Datos}",
                new
                {
                    Colonia = colonia,
                    Municipio = municipio,
                    Estado = estado,
                    CodigoPostal = codigoPostal,
                    Ciudad = ciudad,
                    Pais = pais
                });

            var parameters = new SqlParameter[]
            {
                    new SqlParameter("@Colonia", colonia ?? (object)DBNull.Value),
                    new SqlParameter("@Municipio", municipio ?? (object)DBNull.Value),
                    new SqlParameter("@Estado", estado ?? (object)DBNull.Value),
                    new SqlParameter("@CodigoPostal", codigoPostal ?? (object)DBNull.Value),
                    new SqlParameter("@Ciudad", ciudad ?? (object)DBNull.Value),
                    new SqlParameter("@Pais", pais ?? (object)DBNull.Value)
            };

            var result = await _dbContext.Database
                .SqlQueryRaw<int>("EXEC dbo.GetOrCreateColoniaId_Transaccional @Colonia, @Municipio, @Estado, @CodigoPostal, @Ciudad, @Pais", parameters)
                .FirstOrDefaultAsync();

            if (result == 0 && !string.IsNullOrEmpty(colonia) &&
                !string.IsNullOrEmpty(municipio) && !string.IsNullOrEmpty(estado) &&
                !string.IsNullOrEmpty(codigoPostal))
            {
                _logger.LogWarning("No se pudo obtener/crear colonia para los datos proporcionados");
                throw new InvalidOperationException("El procedimiento almacenado no devolvió un IdColonia válido.");
            }

            _logger.LogInformation("Colonia encontrada/creada con ID: {ColoniaId}", result);
            return result;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Error SQL al obtener/crear IdColonia");
            throw new ApplicationException("Error al acceder a la base de datos para obtener/crear colonia", ex);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error de operación al obtener/crear IdColonia");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al obtener/crear IdColonia");
            throw new ApplicationException("Error inesperado al procesar la colonia", ex);
        }
    }

    public async Task<SB_Periodicidad?> GetPeriodicidadByIdAsync(int idPeriodicidad, CancellationToken cancellationToken = default)
    {
        return await _dbContext.SB_Periodicidad
            .SingleOrDefaultAsync(p => p.IdPeriodicidad == idPeriodicidad, cancellationToken);
    }

    public async Task<COT_Plazo?> GetPlazoByValueAsync(int plazo, CancellationToken cancellationToken = default)
    {
        return await _dbContext.COT_Plazo
            .SingleOrDefaultAsync(p => p.Plazo == plazo, cancellationToken);
    }

    public async Task<bool> PlazoPerteneceAlPlanAsync(int plazo, int idPlan)
    {
        return await _dbContext.COT_PlanPlazo
            .Include(i => i.IdPlazoNavigation)
            .AnyAsync(p => p.IdPlazoNavigation.Plazo == plazo && p.IdPlan == idPlan);
    }
}
