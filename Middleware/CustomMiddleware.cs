using System.Diagnostics;

namespace WebApplication1.Middleware
{
    public class CustomMiddleware
    {
        private readonly RequestDelegate next;
        public CustomMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            Console.WriteLine($"Custom Middleware Request: {context.Request.Path}");
            await next(context);
            stopwatch.Stop();
            Console.WriteLine($"Custom Middleware Response sent. Duration: {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
