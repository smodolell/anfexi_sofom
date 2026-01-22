using Anfx.Profuturo.Sofom.Application.Features.Documentos.DTOs;

namespace Anfx.Profuturo.Sofom.Application.Features.Documentos.Queries;

public record GetDocumentoQuery(string Folio, int IdTipoDocumento) : IRequest<ApiResponseDto<DocumentoModel>>;
