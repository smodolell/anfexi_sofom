using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Interfaces;

namespace Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Strategies.Calculadora;

// 1. CapacidadDescuento
public class CalculadoraCapacidadDescuento : CalculadoraStrategyBase
{
    private readonly ILogger<CalculadoraCapacidadDescuento> _logger;

    public CalculadoraCapacidadDescuento(IUnitOfWork unitOfWork, ILogger<CalculadoraCapacidadDescuento> logger) : base(unitOfWork)
    {
        _logger = logger;
    }

    public override bool AplicaPara(CalculoContextDto context)
    {
        return (CotizadorConstants.TipoCotizacion.EsCapacidadDescuento(context.TipoCotizacion) && !context.EsIMSS);
    }

    public override async Task<OpcionCotizadorDto> GetOpcion(CalculoContextDto context)
    {
        _logger.LogInformation("CalculadoraCapacidadDescuento");
        await LoadData(context);


        var result = new OpcionCotizadorDto();


        return result;
    }
}
