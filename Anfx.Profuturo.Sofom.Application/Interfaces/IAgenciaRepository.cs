using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface IAgenciaRepository
{
    Task<COT_Agencia?> GetByIdAsync(int id);
}