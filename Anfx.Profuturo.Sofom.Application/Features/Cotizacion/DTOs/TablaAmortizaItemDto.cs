namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;

public class TablaAmortizaItemDto
{
    public int NoPago { get; set; }
    public DateTime FecVencimiento { get; set; }
    public decimal SaldoInicial { get; set; }
    public decimal SaldoFinal { get; set; }
    public decimal Capital { get; set; }
    public decimal Interes { get; set; }
    public decimal IVA { get; set; }
    //public decimal TotalRenta { get; set; }
    //public decimal SeguroAuto { get; set; }
    //public decimal SeguroVida { get; set; }
    //public decimal GarantiaExtendida { get; set; }
    //public decimal OtroCargo { get; set; }
    public decimal Total { get; set; }
    //public bool EsValorResidual { get; set; }
    public DateTime FecInicial { get; set; }
    public DateTime FecFinal { get; set; }
}
