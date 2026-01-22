using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 4. MontoDepositar
public class CalculadoraMontoDepositar : CalculadoraStrategyBase
{
    public CalculadoraMontoDepositar(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return context.TipoCotizacion == 4;
    }

    public override async Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);


        return new OpcionCotizadorDto();
    }
}
