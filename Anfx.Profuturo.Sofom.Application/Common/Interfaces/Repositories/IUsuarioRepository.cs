using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByNumeroEmpleadoAsync(string numeroEmpleado);

    Task CreateOneClickUserAsync();
}
