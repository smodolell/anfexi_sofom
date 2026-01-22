using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 3. MontoPrestamo
public class CalculadoraMontoPrestamo : CalculadoraStrategyBase
{
    public CalculadoraMontoPrestamo(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return CotizadorConstants.TipoCotizacion.EsMontoPrestamo(context.TipoCotizacion);
    }

    public async override Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);


        return new OpcionCotizadorDto();
    }
}

