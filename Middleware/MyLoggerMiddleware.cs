namespace TokenDBFiltr.Middleware
{
    public class MyLoggerMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<MyLoggerMiddleware> logger;

        public MyLoggerMiddleware (RequestDelegate next, ILogger<MyLoggerMiddleware> logger)
        {             
            this.next = next;
            this.logger = logger;
        }

        public async Task InvokeAsync (HttpContext context)

        {
            logger.LogInformation("HTTP {Method} {Url}", context.Request.Method, context.Request.Path + context.Request.QueryString);
            Console.WriteLine($"{logger.ToString}");
            await next(context);
        }
    }
}
