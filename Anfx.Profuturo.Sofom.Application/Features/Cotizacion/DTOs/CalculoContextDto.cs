using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Domain.Entities;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

public class CalculoContextDto
{
    public int IdPlan { get; set; }
    public int IdPlazo { get; set; }
    public int IdPeriodicidad { get;  } = CotizadorConstants.ID_PERIODICIDAD_MENSUAL;
    public int IdPension { get; set; }
    public int IdAgencia { get; set; }

    public int TipoCotizacion { get; set; }
    public decimal MontoBase { get; set; }
    public decimal MontoOrfandad { get; set; }
    public decimal? CapacidadPago { get; set; }
    public decimal PorcentajeSeguro { get; set; }
    public decimal PorcentajePencion { get; set; }
    public bool SeguroGastosFunerarios { get; set; }

    public int IdTipoSeguro { get; set; }
    public decimal ValorTasa { get; set; }


    public bool EsReestructura { get; set; }
    public string ContratosReestructura { get; set; } = "";
    public string FolioConfirmacion { get; set; } = "";


    public COT_Plan? Plan { get; set; }
    public COT_Plazo? Plazo { get; set; }
    public COT_Tasa? Tasa { get; set; }
    public COT_Comision? Comision { get; set; }
    public SB_Periodicidad? Periodicidad { get; set; }


    public bool TienePensionHijos => MontoOrfandad >= 1;


    public bool EsIMSS => IdAgencia == CotizadorConstants.ID_AGENCIA_IMSS;

    public decimal InteresAnualIVA { get; set; }


    public int ValorPlazo => _valorPlazo();

    private int _valorPlazo()
    {
        if(Plazo == null)
            return 0;
        else
            return Plazo.Plazo;
    }

    public decimal IngresosMensuales { get; set; }
    public decimal CapacidadPagoInforme { get; set; }
    public decimal MontoPrestamo { get; set; }

}
