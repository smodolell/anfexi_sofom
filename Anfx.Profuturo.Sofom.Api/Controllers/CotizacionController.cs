using Anfx.Profuturo.Sofom.Application.Common.Constants;
using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Commands;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.Queries.SimularCotizacion;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Anfx.Profuturo.Sofom.Api.Controllers;

[ApiController]
public class CotizacionController(
    IMediator mediator,
    IBitacoraService bitacoraService,
    ILogger<CotizacionController> logger
) : ControllerBase
{
    private readonly IMediator _mediator = mediator;
    private readonly IBitacoraService _bitacoraService = bitacoraService;
    private readonly ILogger<CotizacionController> _logger = logger;

    [HttpGet]
    [Route("api/cotizador/")]
    public async Task<CotizacionDto> Cotizador(int TipoCotizacion,
                                         string FechaNacimiento,
                                         decimal IngresosMensuales,
                                         int PensionHijos,
                                         decimal MontoPensionHijos,
                                         int TipoPension,
                                         decimal Monto,
                                         decimal MontoPrestamo,
                                         bool SeguroGastosFunerarios,
                                         int esReestructura,
                                         string contratosReestructura,
                                         int? idPlan,
                                         int? porcentajePensionAlimentacion
                                         )
    {
        _logger.LogInformation("Iniciando [Cotizacion][GET] con " +
            "TipoCotizacion: {TipoCotizacion}," +
            "FechaNacimiento:{FechaNacimiento}," +
            "IngresosMensuales:{IngresosMensuales}," +
            "PensionHijos:{PensionHijos}," +
            "MontoPensionHijos:{MontoPensionHijos}," +
            "TipoPension:{TipoPension}," +
            "Monto:{Monto}," +
            "MontoPrestamo:{MontoPrestamo}," +
            "SeguroGastosFunerarios:{SeguroGastosFunerarios}," +
            "esReestructura:{esReestructura}," +
            "contratosReestructura:{contratosReestructura}," +
            "idPlan:{idPlan}," +
            "porcentajePensionAlimentacion:{porcentajePensionAlimentacion},",
            TipoCotizacion, FechaNacimiento, IngresosMensuales, PensionHijos, MontoPensionHijos,
            TipoPension, Monto, MontoPrestamo, SeguroGastosFunerarios, esReestructura,
            contratosReestructura, idPlan ?? 0, porcentajePensionAlimentacion ?? 0);

        var query = new SimularCotizacionQuery();
        try
        {

            query.TipoCotizacion = TipoCotizacion;
            //model.FechaNacimiento = FechaNacimiento;
            //model.IngresosMensuales = IngresosMensuales;
            //model.PensionHijos = PensionHijos;
            //model.MontoPensionHijos = MontoPensionHijos;
            //model.TipoPension = TipoPension;
            //model.CapacidadPagoInforme = Monto;
            //model.MontoPrestamo = MontoPrestamo;
            //model.SeguroGastosFunerarios = SeguroGastosFunerarios;
            //model.esReestructura = esReestructura;
            //model.contratosReestructura = contratosReestructura;
            query.IdPlan = idPlan ?? 0;
            //model.PorcentajePensionAlimentacion = porcentajePensionAlimentacion ?? 0;
            _bitacoraService.GuardarRequest("Cotizacion", "", query);
            var model = await _mediator.Send(query);
            _logger.LogInformation("[ICotizacionService][Simular] con Model: {@model}", query);

            _bitacoraService.GuardarResponse(query, "");
            return model;
        }
        catch (Exception ex)
        {
            _bitacoraService.GuardarResponse("Cotizacion", ex.Message);
            _logger.LogError(ex, "Error en [Cotizacion][GET]: ocurrió un error inesperado");
            return new CotizacionDto();
        }
    }

    [HttpGet]
    [Route("api/cotizador-test-1")]
    public async Task<CotizacionDto> CotizadorTest(
                                     )
    {

        var query = new SimularCotizacionQuery();
        try
        {


            //model.FechaNacimiento = FechaNacimiento;
            //model.IngresosMensuales = IngresosMensuales;
            //model.PensionHijos = PensionHijos;
            //model.MontoPensionHijos = MontoPensionHijos;
            //model.TipoPension = TipoPension;
            //model.CapacidadPagoInforme = Monto;

            //model.SeguroGastosFunerarios = SeguroGastosFunerarios;
            //model.esReestructura = esReestructura;
            //model.contratosReestructura = contratosReestructura;
            //model.PorcentajePensionAlimentacion = porcentajePensionAlimentacion ?? 0;

            query.TipoCotizacion = CotizadorConstants.TipoCotizacion.CapacidadDescuento;
            query.IdPlan = 1;
            query.IdAgencia = CotizadorConstants.ID_AGENCIA_IMSS;
            query.IdPension = 1;
            query.MontoPrestamo = 50000;
            query.CapacidadPagoInforme = 1000;



            var model = await _mediator.Send(query);

            return model;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }



    [HttpGet]
    [Route("api/cotizador-validator")]
    public async Task<IActionResult> CotizadorTestValidator(
        int TipoCotizacion,
        int IdPlan
    )
    {

        var query = new SimularCotizacionQuery();
        try
        {


            //model.FechaNacimiento = FechaNacimiento;
            //model.IngresosMensuales = IngresosMensuales;
            //model.PensionHijos = PensionHijos;
            //model.MontoPensionHijos = MontoPensionHijos;
            //model.TipoPension = TipoPension;
            //model.CapacidadPagoInforme = Monto;

            //model.SeguroGastosFunerarios = SeguroGastosFunerarios;
            //model.esReestructura = esReestructura;
            //model.contratosReestructura = contratosReestructura;
            //model.PorcentajePensionAlimentacion = porcentajePensionAlimentacion ?? 0;

            query.TipoCotizacion = TipoCotizacion;
            query.IdPlan = IdPlan;
            query.IdAgencia = CotizadorConstants.ID_AGENCIA_IMSS;
            query.IdPension = 1;
            query.MontoPrestamo = 50000;
            query.CapacidadPagoInforme = 1000;



            var result = await _mediator.Send(query);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }
            else
            {
                return BadRequest(result);
            }


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    /// <returns></returns>
    [HttpPost]
    [Route("api/cotizacion/")]
    public async Task<IActionResult> Cotizacion(CotizadorOpcionDto model)
    {

        try
        {
            var respuesta = await _mediator.Send(new ConfirmarCotizacionCommand(model));
            if (respuesta.IsSuccess)
            {
                return Ok(respuesta);
            }
            return BadRequest(respuesta.Errors);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

    }
}
