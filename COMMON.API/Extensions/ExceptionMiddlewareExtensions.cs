using Contracts;
using Entities.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Shared.DataTransferObjects;

namespace COMMON.API.Extensions
{
    public static class ExceptionMiddlewareExtensions
    {
        public static void ConfigureExceptionHandler(this WebApplication app, ILoggerManager logger)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    context.Response.ContentType = "application/json";

                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();

                    if (contextFeature != null)
                    {
                        var exception = contextFeature.Error;
                        var statusCode = exception switch
                        {
                            BadHttpRequestException => StatusCodes.Status400BadRequest,
                            NotFoundException => StatusCodes.Status404NotFound,
                            ConflictException => StatusCodes.Status409Conflict,
                            ReglaNegocioException => StatusCodes.Status422UnprocessableEntity,
                            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                            ArgumentException => StatusCodes.Status400BadRequest,
                            _ => StatusCodes.Status500InternalServerError
                        };

                        context.Response.StatusCode = statusCode;

                        var innerException = exception.InnerException != null
                            ? $" | InnerException: {exception.InnerException.GetType().Name} - {exception.InnerException.Message}"
                            : "";

                        logger.LogError($"Error capturado: {exception.GetType().Name} - {exception.Message}{innerException}", exception);

                        var errorDetails = new RespuestaDto
                        {
                            Error = true,
                            StatusCode = statusCode,
                            Message = $"{exception.Message}{innerException}",
                            Data = ""
                        };

                        await context.Response.WriteAsync(errorDetails.ToString());
                    }
                });
            });
        }
    }
}
