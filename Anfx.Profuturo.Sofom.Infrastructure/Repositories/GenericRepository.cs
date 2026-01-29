using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Domain.Common;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;


class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext _dbContext;
    protected readonly DbSet<T> _dbSet;


    public GenericRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<T>();
    }

    public void Add(T entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(T entity)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<T> GetAll()
    {
        throw new NotImplementedException();
    }

    public async Task<T?> GetByIdAsync(int id ,CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
    }

    public void Update(T entity)
    {
        throw new NotImplementedException();
    }
}
