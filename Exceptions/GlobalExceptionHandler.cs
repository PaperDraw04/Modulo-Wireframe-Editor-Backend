using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using wireframe_api.DTOs.Responses;
using wireframe_api.Exceptions;

namespace wireframe_api.Exceptions;

public class GlobalExceptionHandler : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        var response = context.Exception switch
        {
            ValidationException validationEx => HandleValidationException(validationEx),
            ProyectoNotFoundException notFoundEx => HandleProyectoNotFoundException(notFoundEx),
            ComponenteNotFoundException notFoundEx => HandleComponenteNotFoundException(notFoundEx),
            _ => HandleGenericException(context.Exception)
        };

        context.Result = new ObjectResult(response)
        {
            StatusCode = context.Exception switch
            {
                ValidationException => 400,
                ProyectoNotFoundException => 404,
                ComponenteNotFoundException => 404,
                _ => 500
            }
        };

        context.ExceptionHandled = true;
    }

    private static ErrorResponse HandleValidationException(ValidationException ex)
    {
        return new ErrorResponse
        {
            Error = "ValidationError",
            Message = "Invalid request body",
            ValidationDetails = new List<ValidationDetail>
            {
                new ValidationDetail
                {
                    Field = ex.Field,
                    Message = ex.Message
                }
            }
        };
    }

    private static ErrorResponse HandleProyectoNotFoundException(ProyectoNotFoundException ex)
    {
        return new ErrorResponse
        {
            Error = "NotFound",
            Message = "Project not found",
            Details = $"The project with id '{ex.ProyectoId}' does not exist"
        };
    }

    private static ErrorResponse HandleComponenteNotFoundException(ComponenteNotFoundException ex)
    {
        return new ErrorResponse
        {
            Error = "NotFound",
            Message = "Component not found",
            Details = $"The component with id '{ex.ComponenteId}' does not exist"
        };
    }

    private static ErrorResponse HandleGenericException(Exception ex)
    {
        return new ErrorResponse
        {
            Error = "InternalServerError",
            Message = "An unexpected error occurred",
            Details = "Please contact the system administrator"
        };
    }
}