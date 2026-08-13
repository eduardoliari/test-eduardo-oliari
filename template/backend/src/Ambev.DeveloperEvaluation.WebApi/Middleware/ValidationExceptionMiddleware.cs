using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.WebApi.Common;
using FluentValidation;
using System.Text.Json;

namespace Ambev.DeveloperEvaluation.WebApi.Middleware;

public class ValidationExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ValidationExceptionMiddleware> _logger;

    public ValidationExceptionMiddleware(RequestDelegate next, ILogger<ValidationExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException exception)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, new ErrorResponse
            {
                Type = "ValidationError",
                Error = "Invalid input data",
                Detail = "One or more validation errors occurred",
                Errors = exception.Errors.Select(error => new ErrorDetail
                {
                    Field = error.PropertyName,
                    Message = error.ErrorMessage
                }).ToArray()
            });
        }
        catch (KeyNotFoundException exception)
        {
            await WriteAsync(context, StatusCodes.Status404NotFound,
                CreateError("ResourceNotFound", "Resource not found", exception.Message));
        }
        catch (InvalidOperationException exception)
        {
            await WriteAsync(context, StatusCodes.Status409Conflict,
                CreateError("Conflict", "The request conflicts with the current state", exception.Message));
        }
        catch (ConcurrencyException exception)
        {
            await WriteAsync(context, StatusCodes.Status409Conflict,
                CreateError("ConcurrencyConflict", "The resource was changed", exception.Message));
        }
        catch (DomainException exception)
        {
            await WriteAsync(context, StatusCodes.Status422UnprocessableEntity,
                CreateError("BusinessRuleViolation", "A business rule was violated", exception.Message));
        }
        catch (ArgumentException exception)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest,
                CreateError("InvalidArgument", "Invalid request parameter", exception.Message));
        }
        catch (UnauthorizedAccessException exception)
        {
            await WriteAsync(context, StatusCodes.Status401Unauthorized,
                CreateError("AuthenticationError", "Authentication failed", exception.Message));
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled request error");
            await WriteAsync(context, StatusCodes.Status500InternalServerError,
                CreateError("InternalServerError", "An unexpected error occurred", "The server could not complete the request"));
        }
    }

    private static Task WriteAsync(HttpContext context, int statusCode, ErrorResponse response)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }

    private static ErrorResponse CreateError(string type, string error, string detail)
    {
        return new ErrorResponse
        {
            Type = type,
            Error = error,
            Detail = detail
        };
    }
}
