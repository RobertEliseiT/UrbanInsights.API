using System.Net;
using System.Text.Json;
using UrbanInsights.API.Validators.Exceptions;

namespace UrbanInsights.API.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var response = context.Response;

            switch (exception)
            {
                case AppValidationException validationEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    var isDev = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
                    await response.WriteAsync(JsonSerializer.Serialize(new
                    {
                        type = "ValidationError",
                        errors = isDev ? validationEx.Errors : null,
                        message = isDev
                            ? validationEx.Message
                            : "Validation failed. Please check your input and try again."
                    }));
                    break;

                case InvalidOperationException invalidOp:
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    await response.WriteAsync(JsonSerializer.Serialize(new
                    {
                        type = "BusinessRuleViolation",
                        message = invalidOp.Message
                    }));
                    break;

                case KeyNotFoundException notFound:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    await response.WriteAsync(JsonSerializer.Serialize(new
                    {
                        type = "NotFound",
                        message = notFound.Message
                    }));
                    break;

                default:
                    _logger.LogError(exception, "An unhandled exception occurred");
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

                    await response.WriteAsync(JsonSerializer.Serialize(new
                    {
                        type = "UnhandledError",
                        message = isDevelopment ? exception.Message : "An error occurred while processing your request.",
                        details = isDevelopment ? exception.StackTrace : null
                    }));
                    break;
            }
        }
    }
}