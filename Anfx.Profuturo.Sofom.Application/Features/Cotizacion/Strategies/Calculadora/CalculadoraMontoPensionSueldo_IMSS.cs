using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 2. MontoPensionSueldo  IMSS
public class CalculadoraMontoPensionSueldo_IMSS : CalculadoraStrategyBase
{
    public CalculadoraMontoPensionSueldo_IMSS(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return (
            CotizadorConstants.TipoCotizacion.EsMontoPensionSueldo(context.TipoCotizacion) &&
            context.IdAgencia == CotizadorConstants.ID_AGENCIA_IMSS)
        ;
    }

    public async override Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context)
    {
        await LoadData(context);


        return new OpcionCotizadorDto();
    }
}
