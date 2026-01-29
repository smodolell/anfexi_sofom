using Anfx.Profuturo.Sofom.Application.Common.Interfaces.Persistence;
using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Domain.Entities;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Anfx.Profuturo.Sofom.Application.Features.Catalogos.Queries;

public record GetPlazoByIdQuery(int id) : IRequest<PlazoDto>;



public class GetPlazoByIdQueryHandler(IUnitOfWork unitOfWork,IMapper mapper) : IRequestHandler<GetPlazoByIdQuery, PlazoDto?>
{


    public async Task<PlazoDto?> Handle(GetPlazoByIdQuery request, CancellationToken cancellationToken)
    {
        //var plazo = await unitOfWork.Repository<COT_Plazo>()
        //    .GetByIdAsync(request.id);
        return Task.FromResult<PlazoDto?>(null).Result;
        //return plazo is null ? null : mapper.Map<PlazoDto>(plazo);
    }

}