
namespace Anfx.Profuturo.Sofom.Application.Common.DTOs;

/// <summary>
/// DTO para respuestas paginadas
/// </summary>
public class PagedApiResponseDto<T> : ApiResponseDto<T>
{
    /// <summary>
    /// Número de página actual
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Tamaño de página
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Total de páginas
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Total de registros
    /// </summary>
    public long TotalRecords { get; set; }

    /// <summary>
    /// Indica si hay página anterior
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Indica si hay página siguiente
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// Crea una respuesta paginada exitosa
    /// </summary>
    public static PagedApiResponseDto<T> SuccessResponse(
        T data,
        int pageNumber,
        int pageSize,
        long totalRecords,
        string message = "Datos obtenidos exitosamente")
    {
        return new PagedApiResponseDto<T>
        {
            Success = true,
            Data = data,
            Message = message,
            StatusCode = 200,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
        };
    }

    /// <summary>
    /// Establece la información de paginación
    /// </summary>
    public PagedApiResponseDto<T> WithPagination(int pageNumber, int pageSize, long totalRecords)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalRecords = totalRecords;
        TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
        return this;
    }
}

