namespace SimpleCourseraApi.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip authentication for swagger endpoints
            if (context.Request.Path.StartsWithSegments("/swagger") || 
                context.Request.Path.StartsWithSegments("/favicon.ico"))
            {
                await _next(context);
                return;
            }

            // Simple API key authentication
            if (!context.Request.Headers.ContainsKey("X-API-Key"))
            {
                _logger.LogWarning("Request missing API key from {RemoteIP}", context.Connection.RemoteIpAddress);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key is required. Include X-API-Key header with value 'simple-api-key-123'");
                return;
            }

            var apiKey = context.Request.Headers["X-API-Key"].ToString();
            if (apiKey != "simple-api-key-123")
            {
                _logger.LogWarning("Invalid API key attempt from {RemoteIP}", context.Connection.RemoteIpAddress);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }

            _logger.LogInformation("Request authenticated successfully for {RemoteIP}", context.Connection.RemoteIpAddress);
            await _next(context);
        }
    }
}