using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;


namespace Anfx.Profuturo.Sofom.Application.Features.Documentos.Queries;

public record GetEstatusTramiteQuery(string Folio) : IRequest<ApiResponseDto<DocumentDto>>;

