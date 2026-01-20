using Anfx.Profuturo.Sofom.Application.Features.Catalogos.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Anfx.Profuturo.Sofom.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PlazosController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var plazo = await mediator.Send(new GetPlazoByIdQuery(id));
        if (plazo == null)
        {
            return NotFound();
        }
        return Ok(plazo);
    }
}
