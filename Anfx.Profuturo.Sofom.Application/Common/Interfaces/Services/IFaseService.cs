using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;

namespace Anfx.Profuturo.Sofom.Application.Common.Interfaces.Services;

public interface IFaseService
{
    List<FaseItem> ObtenerFaltantes(string folio);
}
