using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;

public interface IUnitOfWork : IDisposable
{


    ICatalogoRepository Catalogos { get; }
    IContratoRepository Contratos { get; }
    IPlanRepository Planes { get; }
    IDocumentoRepository Documentos { get; }
    ISolicitudRepository Solicitudes { get; }
    ICotizadorRepository Cotizadores { get; }
    IFaseRepository Fases { get; }
    IExpedienteRepository Expedientes { get; }

    //IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> SaveAsync(CancellationToken cancellationToken = default);


    Task BeginTransactionAsync(CancellationToken cancellationToken = default);


    Task CommitTransactionAsync(CancellationToken cancellationToken = default);


    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);



}

