using Microsoft.AspNetCore.Mvc;

namespace web_api.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            catch (Exception exception)
            {
                _logger.LogError(exception, "Unhandled error in {Method} {Path}", context.Request.Method, context.Request.Path);

                // The status code can no longer change once the response has started.
                if (context.Response.HasStarted)
                {
                    throw;
                }

                await WriteProblem(context.Response);
            }
        }

        private static async Task WriteProblem(HttpResponse response)
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred."
            };

            response.Clear();
            response.StatusCode = StatusCodes.Status500InternalServerError;
            await response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}
