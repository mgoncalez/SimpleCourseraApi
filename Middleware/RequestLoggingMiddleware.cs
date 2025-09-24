using System.Diagnostics;

namespace SimpleCourseraApi.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var request = context.Request;

            _logger.LogInformation("Incoming Request: {Method} {Path} from {RemoteIP} at {Timestamp}",
                request.Method,
                request.Path,
                context.Connection.RemoteIpAddress,
                DateTime.UtcNow);

            await _next(context);

            stopwatch.Stop();
            var response = context.Response;

            _logger.LogInformation("Completed Request: {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds}ms",
                request.Method,
                request.Path,
                response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }
}