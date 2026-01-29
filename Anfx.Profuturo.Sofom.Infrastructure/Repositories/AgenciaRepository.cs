using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class AgenciaRepository(ApplicationDbContext context) : IAgenciaRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<COT_Agencia?> GetByIdAsync(int id)
    {
        return await _context.COT_Agencia
           .AsNoTracking()
           .FirstOrDefaultAsync(a => a.IdAgencia == id);
    }
}
