using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 2. MontoPensionSueldo 
public class CalculadoraMontoPensionSueldo : CalculadoraStrategyBase
{
    public CalculadoraMontoPensionSueldo(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return context.TipoCotizacion == 2;
    }

    public async override Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);


        return new OpcionCotizadorDto();
    }
}
