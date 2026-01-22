using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 4. MontoDepositar
public class CalculadoraMontoDepositar_IMSS : CalculadoraStrategyBase
{
    public CalculadoraMontoDepositar_IMSS(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return context.TipoCotizacion == 4 && context.IdAgencia == CotizadorConstants.ID_AGENCIA_IMSS;
    }

    public override async Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);


        return new OpcionCotizadorDto();
    }
}