
namespace Anfx.Profuturo.Sofom.Application.Common.DTOs;

/// <summary>
/// DTO para respuestas unificadas de la API
/// </summary>
/// <typeparam name="T">Tipo de datos de la respuesta</typeparam>
public class ApiResponseDto<T>
{
    /// <summary>
    /// Indica si la operación fue exitosa
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Mensaje descriptivo de la respuesta
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Datos de la respuesta
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Lista de errores detallados
    /// </summary>
    public List<ApiError> Errors { get; set; } = new();

    /// <summary>
    /// Timestamp de la respuesta
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Código de estado HTTP
    /// </summary>
    public int StatusCode { get; set; }

    #region Métodos Factory Estáticos

    /// <summary>
    /// Crea una respuesta exitosa con datos
    /// </summary>
    public static ApiResponseDto<T> SuccessResponseWithData(T data, string message = "Operación exitosa", int statusCode = 200)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data), "Los datos no pueden ser nulos para una respuesta exitosa");

        return new ApiResponseDto<T>
        {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta exitosa (puede o no tener datos)
    /// </summary>
    public static ApiResponseDto<T> SuccessResponse(string message = "Operación exitosa", int statusCode = 200)
    {
        return new ApiResponseDto<T>
        {
            Success = true,
            Message = message,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de error
    /// </summary>
    public static ApiResponseDto<T> ErrorResponse(string message = "Error en la operación", List<ApiError>? errors = null, int statusCode = 500)
    {
        return new ApiResponseDto<T>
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
    public static ApiResponseDto<T> ErrorResponse(string message = "Error en la operación", string? error = null, int statusCode = 500)
    {
        var errors = new List<ApiError>();
        if (!string.IsNullOrEmpty(error))
        {
            errors.Add(new ApiError { Message = error });
        }

        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Errors = errors,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de error con código de error específico
    /// </summary>
    public static ApiResponseDto<T> ErrorResponse(string message, string errorCode, string errorDetails = "", int statusCode = 500)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Errors = new List<ApiError> { new ApiError { Code = errorCode, Message = message, Details = errorDetails } },
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de error con mensaje y código de estado
    /// </summary>
    public static ApiResponseDto<T> ErrorResponse(string message, int statusCode)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de validación fallida
    /// </summary>
    public static ApiResponseDto<T> ValidationErrorResponse(string message = "Datos de entrada inválidos", List<string>? validationErrors = null, int statusCode = 400)
    {
        var errors = validationErrors?
            .Select(e => new ApiError { Code = "VALIDATION_ERROR", Message = e })
            .ToList() ?? new List<ApiError>();

        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Errors = errors,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Crea una respuesta de recurso no encontrado
    /// </summary>
    public static ApiResponseDto<T> NotFoundResponse(string message = "Recurso no encontrado")
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            StatusCode = 404
        };
    }

    /// <summary>
    /// Crea una respuesta de no autorizado
    /// </summary>
    public static ApiResponseDto<T> UnauthorizedResponse(string message = "No autorizado")
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            StatusCode = 401
        };
    }

    /// <summary>
    /// Crea una respuesta de acceso prohibido
    /// </summary>
    public static ApiResponseDto<T> ForbiddenResponse(string message = "Acceso prohibido")
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            StatusCode = 403
        };
    }

    #endregion

    #region Métodos Fluidos (Fluent API)

    /// <summary>
    /// Establece el código de estado HTTP
    /// </summary>
    public ApiResponseDto<T> WithStatusCode(int statusCode)
    {
        StatusCode = statusCode;
        return this;
    }

    /// <summary>
    /// Añade un error a la respuesta
    /// </summary>
    public ApiResponseDto<T> WithError(ApiError error)
    {
        Success = false;
        Errors.Add(error);
        return this;
    }

    /// <summary>
    /// Añade un error simple a la respuesta
    /// </summary>
    public ApiResponseDto<T> WithError(string errorMessage, string errorCode = "ERROR", string details = "")
    {
        Success = false;
        Errors.Add(new ApiError { Code = errorCode, Message = errorMessage, Details = details });
        return this;
    }

    /// <summary>
    /// Añade múltiples errores a la respuesta
    /// </summary>
    public ApiResponseDto<T> WithErrors(IEnumerable<ApiError> errors)
    {
        Success = false;
        Errors.AddRange(errors);
        return this;
    }

    /// <summary>
    /// Establece el mensaje de la respuesta
    /// </summary>
    public ApiResponseDto<T> WithMessage(string message)
    {
        Message = message;
        return this;
    }

    /// <summary>
    /// Establece los datos de la respuesta
    /// </summary>
    public ApiResponseDto<T> WithData(T data)
    {
        Data = data;
        Success = true;
        return this;
    }

    /// <summary>
    /// Marca la respuesta como exitosa
    /// </summary>
    public ApiResponseDto<T> AsSuccess(string message = "Operación exitosa")
    {
        Success = true;
        Message = message;
        Errors.Clear();
        return this;
    }

    /// <summary>
    /// Marca la respuesta como fallida
    /// </summary>
    public ApiResponseDto<T> AsFailure(string message = "Error en la operación")
    {
        Success = false;
        Message = message;
        return this;
    }

    #endregion
}

