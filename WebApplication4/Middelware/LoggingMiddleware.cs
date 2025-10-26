using System.Diagnostics;

namespace WebApplication4.Middelware
{ 
    public class LoggingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<LoggingMiddleware> logger;

        public LoggingMiddleware(RequestDelegate _next,ILogger<LoggingMiddleware> _logger)
        {
            next = _next;
            logger = _logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
           var sw=Stopwatch.StartNew();
            Console.WriteLine($"request path:{context.Request.Path}, method:{context.Request.Method}");
            await next(context);
            sw.Stop();
            Console.WriteLine($"response status code:{context.Response.StatusCode}, time taken:{sw.ElapsedMilliseconds}ms");
        }
    }
}
