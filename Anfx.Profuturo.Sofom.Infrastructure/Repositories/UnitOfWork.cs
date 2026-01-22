using Anfx.Profuturo.Sofom.Application.Interfaces;
using Anfx.Profuturo.Sofom.Domain.Common;
using Anfx.Profuturo.Sofom.Domain.Entities;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext = context;

    public IDocumentoRepository Documentos => new DocumentoRepository(_dbContext);

    public ICotizadorRepository Cotizadores => new CotizadorRepository(_dbContext);

    public ISolicitudRepository Solicitudes => new SolicitudRepocitory(_dbContext);

    public IFaseRepository Fases => throw new NotImplementedException();

    public ICatalogoRepository Catalogos => new CatalogoRepository(_dbContext);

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

    public void Dispose() => _dbContext.Dispose();

    //public int GetConsecutivoId(string nombreTabla)
    //{
    //    var consecutivo = _dbContext.Consecutivo.FirstOrDefault(r => r.NombreTabla == nombreTabla);

    //    if (consecutivo != null)
    //    {
    //        consecutivo.IdConsecutivo++;
    //        consecutivo.FecUltimoCambio = DateTime.Now;
    //    }
    //    else
    //    {
    //        consecutivo = new Consecutivo
    //        {
    //            NombreTabla = nombreTabla,
    //            IdConsecutivo = 1,
    //            FecUltimoCambio = DateTime.Now
    //        };
    //        _dbContext.Consecutivo.Add(consecutivo);
    //    }
    //    return consecutivo.IdConsecutivo;
    //}

}
