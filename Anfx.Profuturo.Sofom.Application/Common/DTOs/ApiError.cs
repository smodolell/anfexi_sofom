
namespace Anfx.Profuturo.Sofom.Application.Common.DTOs;

/// <summary>
/// DTO para errores detallados de la API
/// </summary>
public class ApiError
{
    /// <summary>
    /// Código único del error
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Mensaje descriptivo del error
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detalles adicionales del error
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Campo relacionado con el error (útil para errores de validación)
    /// </summary>
    public string? Field { get; set; }

    /// <summary>
    /// Crea un error de validación
    /// </summary>
    public static ApiError ValidationError(string message, string field = "", string details = "")
    {
        return new ApiError
        {
            Code = "VALIDATION_ERROR",
            Message = message,
            Field = field,
            Details = details
        };
    }

    /// <summary>
    /// Crea un error del sistema
    /// </summary>
    public static ApiError SystemError(string message, string details = "")
    {
        return new ApiError
        {
            Code = "SYSTEM_ERROR",
            Message = message,
            Details = details
        };
    }
}

