using Genasys.OrderProcessing.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using ValidationException = Genasys.OrderProcessing.Application.Common.Exceptions.ValidationException;

namespace Genasys.OrderProcessing.Api.Middleware
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var response = context.Response;

            var problemDetails = new ProblemDetails
            {
                Instance = context.Request.Path,
            };

            switch (exception)
            {
                case ValidationException ex:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    problemDetails.Title = "Validation Error";
                    problemDetails.Status = (int)HttpStatusCode.BadRequest;
                    problemDetails.Extensions["errors"] = ex.Errors;
                    _logger.LogWarning("Validation failed: {Errors}", JsonSerializer.Serialize(ex.Errors));
                    break;

                case NotFoundException ex:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    problemDetails.Title = "Resource Not Found";
                    problemDetails.Detail = ex.Message;
                    problemDetails.Status = (int)HttpStatusCode.NotFound;
                    _logger.LogWarning(ex.Message);
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    problemDetails.Title = "An unexpected error occurred";
                    problemDetails.Detail = "An internal server error has occurred. Please try again later.";
                    problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                    _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
                    break;
            }

            await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
        }
    }
}
