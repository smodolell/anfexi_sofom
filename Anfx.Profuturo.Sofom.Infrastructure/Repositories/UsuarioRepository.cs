using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class UsuarioRepository(ApplicationDbContext dbContext) : IUsuarioRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task CreateOneClickUserAsync()
    {
        try
        {
            var result = _dbContext.Database
                                .SqlQuery<string>($"EXEC sp_CrearUsuarioOneClic")
                                .AsEnumerable()
                                .FirstOrDefault();

            if (!string.IsNullOrEmpty(result))
            {
                if (result.StartsWith("ERROR:"))
                {
                    throw new InvalidOperationException(result);
                }

                await Task.CompletedTask;
            }
            else
            {
                throw new Exception("Error desconocido: El procedimiento almacenado no devolvió un resultado.");
            }
        }
        catch (SqlException ex)
        {
            throw new Exception($"Error SQL al generar usuario: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new Exception($"Error inesperado al generar usuario: {ex.Message}");
        }
    }



    public async Task<Usuario?> GetByNumeroEmpleadoAsync(string numeroEmpleado)
    {
        return await _dbContext.Usuario
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.NumeroEmpleado == numeroEmpleado);
    }
}
