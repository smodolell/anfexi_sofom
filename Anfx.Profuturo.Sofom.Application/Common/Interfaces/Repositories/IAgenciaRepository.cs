using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

public interface IAgenciaRepository
{
    Task<COT_Agencia?> GetByIdAsync(int id);
}