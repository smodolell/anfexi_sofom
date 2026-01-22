namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface IUnitOfWork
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


    //int GetConsecutivoId(string nombreTabla);
}

