using Entities;
using Services;

namespace web_api.Middlewares
{
    public class RatingMiddleware
    {
        // The sizes of the columns in the RATING table. A longer value would make the insert fail.
        private const int MaxHostLength = 50;
        private const int MaxPathLength = 50;
        private const int MaxRefererLength = 100;

        private readonly RequestDelegate _next;
        private readonly ILogger<RatingMiddleware> _logger;

        public RatingMiddleware(RequestDelegate next, ILogger<RatingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext, IRatingService ratingService)
        {
            var rating = new Rating
            {
                Host = Shorten(httpContext.Request.Host.ToString(), MaxHostLength),
                Method = httpContext.Request.Method,
                Path = Shorten(httpContext.Request.Path.ToString(), MaxPathLength),
                Referer = Shorten(httpContext.Request.Headers.Referer.FirstOrDefault(), MaxRefererLength),
                UserAgent = httpContext.Request.Headers.UserAgent.FirstOrDefault(),
                RecordDate = DateTime.Now
            };

            try
            {
                await ratingService.AddRating(rating);
            }
            catch (Exception exception)
            {
                // A failed save must not make the request itself fail.
                _logger.LogError(exception, "Saving the rating of {Method} {Path} failed", rating.Method, rating.Path);
            }

            await _next(httpContext);
        }

        private static string? Shorten(string? value, int maxLength)
        {
            if (value == null || value.Length <= maxLength)
                return value;
            return value.Substring(0, maxLength);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class RatingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRatingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RatingMiddleware>();
        }
    }
}
