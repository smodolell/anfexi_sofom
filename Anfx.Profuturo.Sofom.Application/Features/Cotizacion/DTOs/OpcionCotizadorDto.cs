namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

public class OpcionCotizadorDto
{
    
    public string FolioConfirmacion { get; set; } = string.Empty;
    public int? esReestructura { get; set; }

    /// <summary>
    /// Contrato a Restructurar
    /// </summary>
    public string ContratosReestructura { get; set; } = string.Empty;
    /// <summary>
    /// Plazo
    /// </summary>
    public int Plazo { get; set; }
    /// <summary>
    /// Monto del Prestamo
    /// </summary>
    public decimal MontoPrestamo { get; set; }
    public decimal Seguro { get; set; } = 0;
    public decimal PorcentajeSeguro { get; set; }
    public decimal DescuentoMensual { get; set; }
    public decimal PrestamoMenosSeguro { get; set; }
    public decimal Tasa { get; set; }
    public decimal MontoAproximadoDeposito { get; set; }
    public int idPlan { get; set; }
    public decimal CAT { get; set; }
    public List<TablaAmortizaItemDto> TablaAmortiza { get; set; } = new List<TablaAmortizaItemDto>();
}
