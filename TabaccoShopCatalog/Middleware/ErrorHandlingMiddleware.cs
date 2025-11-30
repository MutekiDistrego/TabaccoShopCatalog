using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using TabaccoShopCatalog.BLL.Exceptions; 

namespace TabaccoShopCatalog.API.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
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

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var problem = new ProblemDetails
            {
                Instance = context.Request.Path,
                Title = "An unexpected error occurred",
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = _env.IsDevelopment() ? ex.ToString() : "Internal server error. Please contact support."
            };

            _logger.LogError(ex, "Unhandled exception at {Path}", context.Request.Path);

            switch (ex)
            {
                case EntityNotFoundException enf:
                    problem.Title = "Entity not found";
                    problem.Status = (int)HttpStatusCode.NotFound;
                    problem.Detail = enf.Message;
                    break;

                case ValidationException vex:
                    problem.Title = "Validation failed";
                    problem.Status = (int)HttpStatusCode.BadRequest;
                    problem.Detail = vex.Message;
                    break;

                case ConflictException cex:
                    problem.Title = "Conflict detected";
                    problem.Status = (int)HttpStatusCode.Conflict;
                    problem.Detail = cex.Message;
                    break;

                default:
                    problem.Status = (int)HttpStatusCode.InternalServerError;
                    break;
            }

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = problem.Status ?? 500;
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
