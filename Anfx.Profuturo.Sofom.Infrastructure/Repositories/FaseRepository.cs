using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Repositories;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Infrastructure.Persitence;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Anfx.Profuturo.Sofom.Infrastructure.Repositories;

internal class FaseRepository(ApplicationDbContext dbContext, IConsecutivoService consecutivoService) : IFaseRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IConsecutivoService _consecutivoService = consecutivoService;

    public Task<List<OT_Fase>> GetAll()
    {
        throw new NotImplementedException();
    }

    public Task<OT_Fase?> GetByIdAsync(int idFase)
    {
        throw new NotImplementedException();
    }

    public async Task SaveFaseSolicitudAsync(int idSolicitud, string clave, bool completo = true)
    {
        var solicitud = await _dbContext.OT_Solicitud.FirstOrDefaultAsync(r => r.IdSolicitud == idSolicitud);
        if (solicitud == null) throw new Exception("No se encontró la solicitud");

        var fase = _dbContext.OT_Fase.FirstOrDefault(r => r.ClaveUnica == clave);
        if (fase == null) throw new Exception("No se encontró la fase con la clave proporcionada");

        var consecutivo = await _consecutivoService.ObtenerSiguienteConsecutivoAsync("OT_FaseHistoria");
        if (!consecutivo.Success) throw new Exception("No se pudo obtener el consecutivo para OT_FaseHistoria");

        var idConsecutivo = consecutivo.ConsecutivoGenerado ;


        var oFaseHistoria = new OT_FaseHistoria
        {
            IdFaseHistoria = idConsecutivo,
            IdFase = fase.IdFase,
            IdSolicitud = solicitud.IdSolicitud,
            IdEstatusFase = completo ? 4 : 1,
            FechaEntrada = DateTime.Now,
            FechaUltimaModificacion = DateTime.Now,
            Comentario = "Prestamo por One Click",
            Activo = true,
            IdUsuario = solicitud.IdAsesor
        };
        await _dbContext.OT_FaseHistoria.AddAsync(oFaseHistoria);
        
    }
}
