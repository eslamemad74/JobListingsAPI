namespace JobListingsAPI.Middleware
{
    public class RequestLoggerMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // بنحفظ الوقت قبل ما الـ request يتنفذ
            var startTime = DateTime.Now;
            var method = context.Request.Method;
            var path = context.Request.Path;

            // بنكمل تنفيذ الـ request
            await _next(context);

            // بعد ما الـ response اتعمل، بنحسب الوقت اللي اخده
            var duration = (DateTime.Now - startTime).TotalMilliseconds;
            var statusCode = context.Response.StatusCode;

            // بنطبع الـ log بالـ format المطلوب في الـ task
            Console.WriteLine(
                $"[{startTime:yyyy-MM-dd HH:mm:ss}] {method} {path} → {statusCode} (took {duration:F0}ms)"
            );
        }
    }
}