using Anfx.Profuturo.Sofom.Application.Features.Cotizacion.DTOs;
using Anfx.Profuturo.Sofom.Domain.Entities;
using AutoMapper;

namespace Anfx.Profuturo.Sofom.Application.Features.Catalogos;

class CatalogosMappingProfile : Profile
{
    public CatalogosMappingProfile()
    {
        CreateMap<COT_Plazo,PlazoDto>()
            .ForMember(o => o.PlazoId, d => d.MapFrom(m => m.IdPlazo)); 
    }
}
