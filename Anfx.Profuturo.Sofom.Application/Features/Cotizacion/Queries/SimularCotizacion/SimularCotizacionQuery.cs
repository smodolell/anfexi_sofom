using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using FluentValidation;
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
public class SimularCotizacionQueryValidator : AbstractValidator<SimularCotizacionQuery>
{

    public SimularCotizacionQueryValidator()
    {
        When(x => CotizadorConstants.TipoCotizacion.EsMontoPension(x.TipoCotizacion), () =>
        {

        });
        When(x => CotizadorConstants.TipoCotizacion.EsMontoPension(x.TipoCotizacion), () =>
        {

        });
    }
}