
namespace Anfx.Profuturo.Sofom.Application.Common.DTOs;

/// <summary>
/// DTO para respuestas sin datos específicos
/// </summary>
public class ApiResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<ApiError> Errors { get; set; } = new();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public int StatusCode { get; set; }

    #region Métodos Factory

    /// <summary>
    /// Crea una respuesta exitosa sin datos
    /// </summary>
    public static ApiResponseDto SuccessResponse(string message = "Operación exitosa", int statusCode = 200)
    {
        return new ApiResponseDto
        {
            Success = true,
            Message = message,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de error sin datos
    /// </summary>
    public static ApiResponseDto ErrorResponse(string message = "Error en la operación", List<ApiError>? errors = null, int statusCode = 500)
    {
        return new ApiResponseDto
        {
            Success = false,
            Message = message,
            Errors = errors ?? new List<ApiError>(),
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de error con un solo error
    /// </summary>
    public static ApiResponseDto ErrorResponse(string message = "Error en la operación", string? error = null, int statusCode = 500)
    {
        var errors = new List<ApiError>();
        if (!string.IsNullOrEmpty(error))
        {
            errors.Add(new ApiError { Message = error });
        }

        return new ApiResponseDto
        {
            Success = false,
            Message = message,
            Errors = errors,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de validación fallida
    /// </summary>
    public static ApiResponseDto ValidationErrorResponse(string message = "Datos de entrada inválidos", List<string>? errors = null)
    {
        var apiErrors = errors?
            .Select(e => new ApiError { Code = "VALIDATION_ERROR", Message = e })
            .ToList() ?? new List<ApiError>();

        return new ApiResponseDto
        {
            Success = false,
            Message = message,
            Errors = apiErrors,
            StatusCode = 400
        };
    }

    /// <summary>
    /// Crea una respuesta de recurso no encontrado
    /// </summary>
    public static ApiResponseDto NotFoundResponse(string message = "Recurso no encontrado")
    {
        return new ApiResponseDto
        {
            Success = false,
            Message = message,
            StatusCode = 404
        };
    }

    /// <summary>
    /// Crea una respuesta de no autorizado
    /// </summary>
    public static ApiResponseDto UnauthorizedResponse(string message = "No autorizado")
    {
        return new ApiResponseDto
        {
            Success = false,
            Message = message,
            StatusCode = 401
        };
    }

    /// <summary>
    /// Crea una respuesta con datos tipados
    /// </summary>
    public static ApiResponseDto<T> Create<T>(T data, string message = "Operación exitosa", int statusCode = 200)
    {
        return ApiResponseDto<T>.SuccessResponseWithData(data, message, statusCode);
    }

    #endregion

    #region Métodos Fluidos

    public ApiResponseDto WithStatusCode(int statusCode)
    {
        StatusCode = statusCode;
        return this;
    }

    public ApiResponseDto WithError(ApiError error)
    {
        Success = false;
        Errors.Add(error);
        return this;
    }

    public ApiResponseDto WithMessage(string message)
    {
        Message = message;
        return this;
    }

    public ApiResponseDto AsSuccess(string message = "Operación exitosa")
    {
        Success = true;
        Message = message;
        Errors.Clear();
        return this;
    }

    public ApiResponseDto AsFailure(string message = "Error en la operación")
    {
        Success = false;
        Message = message;
        return this;
    }

    #endregion
}

