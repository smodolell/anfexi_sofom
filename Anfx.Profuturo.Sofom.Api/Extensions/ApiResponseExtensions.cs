using Anfx.Profuturo.Sofom.Application.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Anfx.Profuturo.Sofom.Api.Extensions;

/// <summary>
/// Extensiones para convertir respuestas a IActionResult
/// </summary>
public static class ApiResponseExtensions
{
    /// <summary>
    /// Convierte una ApiResponseDto a IActionResult
    /// </summary>
    public static IActionResult ToActionResult<T>(this ApiResponseDto<T> response)
    {
        return new ObjectResult(response)
        {
            StatusCode = response.StatusCode
        };
    }

    /// <summary>
    /// Convierte una ApiResponseDto simple a IActionResult
    /// </summary>
    public static IActionResult ToActionResult(this ApiResponseDto response)
    {
        return new ObjectResult(response)
        {
            StatusCode = response.StatusCode
        };
    }

    /// <summary>
    /// Convierte una respuesta paginada a IActionResult
    /// </summary>
    public static IActionResult ToActionResult<T>(this PagedApiResponseDto<T> response)
    {
        return new ObjectResult(response)
        {
            StatusCode = response.StatusCode
        };
    }

    /// <summary>
    /// Crea una respuesta exitosa con ActionResult
    /// </summary>
    public static IActionResult OkResult<T>(T data, string message = "Operación exitosa")
    {
        return ApiResponseDto<T>.SuccessResponseWithData(data, message).ToActionResult();
    }

    /// <summary>
    /// Crea una respuesta de error con ActionResult
    /// </summary>
    public static IActionResult ErrorResult(string message, int statusCode = 500)
    {
        return ApiResponseDto.ErrorResponse(message,new List<ApiError>(), statusCode).ToActionResult();
    }

    /// <summary>
    /// Crea una respuesta de validación con ActionResult
    /// </summary>
    public static IActionResult ValidationErrorResult(string message, List<string> errors)
    {
        return ApiResponseDto.ValidationErrorResponse(message, errors).ToActionResult();
    }
}
