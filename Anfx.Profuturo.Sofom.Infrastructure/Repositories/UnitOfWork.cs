using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Domain.Common;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore.Storage;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

public class UnitOfWork(ApplicationDbContext context,IConsecutivoService consecutivoService) : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext = context;
    private readonly IConsecutivoService consecutivoService = consecutivoService;
    private IDbContextTransaction? _transaction;
    public IDocumentoRepository Documentos => new DocumentoRepository(_dbContext);

    public ICotizadorRepository Cotizadores => new CotizadorRepository(_dbContext);

    public ISolicitudRepository Solicitudes => new SolicitudRepository(_dbContext,consecutivoService);

    public IFaseRepository Fases => throw new NotImplementedException();

    public ICatalogoRepository Catalogos => throw new NotImplementedException();

    public IPlanRepository Planes => new PlanRepository(_dbContext);

    public IExpedienteRepository Expedientes => throw new NotImplementedException();

    public IContratoRepository Contratos => new ContratoRepository(_dbContext);

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        return new GenericRepository<T>(_dbContext);
    }

    public async Task<int> SaveAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }


    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            _transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            if (_transaction != null)
                await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        await DisposeTransactionAsync();
    }

    private async Task DisposeTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _dbContext?.Dispose();
        GC.SuppressFinalize(this);
    }
}
