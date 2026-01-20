using Anfx.Profuturo.Application.Features.Catalogos.DTOs;
using Anfx.Profuturo.Sofom.Domain.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Anfx.Profuturo.Sofom.Application.Features.Catalogos;

class CatalogosMappingProfile : Profile
{
    public CatalogosMappingProfile()
    {
        CreateMap<COT_Plazo,PlazoDto>()
            .ForMember(o => o.PlazoId, d => d.MapFrom(m => m.Id)); 
    }
}
