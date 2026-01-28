using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Interfaces;

public interface IReestructuracionRepository
{


    Task<RC_Reestructuracion?> GetByIdAsync(int idSolicitud);

    /// <summary>
    /// Ultima Reestructuracion buscada por el id contrato
    /// </summary>
    /// <param name="idContrato"></param>
    /// <returns></returns>
    Task<RC_Reestructuracion?> GetLastByIdContratoAsync(int idContrato);
    Task<RC_Reestructuracion?> GetLastByIdSolicitudAsync(int idSolicitud);




    Task<decimal> EjecutarSaldoLiquidacionAsync(int idContrato, DateTime fecha);


    Task<ProcedimientoResult> EjecutarIniciarReestructuracionAsync(int idContrato);
    Task<ProcedimientoResult> EjecutarIniciarReestructuracionIMSSAsync(int idContrato);

    Task<List<int>> GetIdsContratosByContratosAsync(List<string> contratos);
    Task UpdateAsync(RC_Reestructuracion reestructuracion);
    Task UpdateBatchAsync(List<int> idsReestructuracion, int? idSolicitudNew);
}


public class ProcedimientoResult
{
    public string Mensaje { get; set; }
    public bool EsError { get; set; }
    public int? IdReestructuraActual { get; set; }
}