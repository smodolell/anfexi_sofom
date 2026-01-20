using Anfx.Profuturo.Sofom.Domain.Common;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;


public interface IUnitOfWork
{
    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> SaveAsync(CancellationToken cancellationToken = default);
}

