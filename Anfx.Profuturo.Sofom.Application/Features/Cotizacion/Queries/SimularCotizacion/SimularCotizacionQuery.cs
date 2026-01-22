using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using MediatR;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Queries.SimularCotizacion;

public class SimularCotizacionQuery : IRequest<CotizacionDto>
{
    public int TipoCotizacion { get; set; }
    public int IdPlan { get; set; }
    public int IdAgencia { get; set; }
    public int IdPension { get; set; }
    public decimal MontoPrestamo { get; set; }
    public decimal CapacidadPagoInforme { get; set; }

}
