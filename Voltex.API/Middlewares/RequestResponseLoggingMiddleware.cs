namespace Voltex.API.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
            private readonly RequestDelegate _next;
            private readonly bool _isRequestResponseLoggingEnabled;
            private readonly ILogger<RequestResponseLoggingMiddleware> _logger;
            public RequestResponseLoggingMiddleware(RequestDelegate next, IConfiguration config , ILogger<RequestResponseLoggingMiddleware> logger)
            {
                _next = next;
                _logger = logger;
                _isRequestResponseLoggingEnabled = config.GetValue<bool>("EnableRequestResponseLogging", false);
            }

            public async Task InvokeAsync(HttpContext httpContext)
            {
                // Middleware is enabled only when the EnableRequestResponseLogging config value is set.
                if (_isRequestResponseLoggingEnabled)
                {
                var request = await ReadBodyFromRequest(httpContext.Request);

                    _logger.LogInformation("Request: {}", request);

 
                    var originalResponseBody = httpContext.Response.Body;
                    using var newResponseBody = new MemoryStream();
                    httpContext.Response.Body = newResponseBody;

                    // Call the next middleware in the pipeline
                    await _next(httpContext);

                    newResponseBody.Seek(0, SeekOrigin.Begin);
                    var responseBodyText = await new StreamReader(httpContext.Response.Body).ReadToEndAsync();
                    _logger.LogInformation("Response: {}", responseBodyText);

                    newResponseBody.Seek(0, SeekOrigin.Begin);
                    await newResponseBody.CopyToAsync(originalResponseBody);
                }
                else
                {
                    await _next(httpContext);
                }
            }

            private static string FormatHeaders(IHeaderDictionary headers) => string.Join(", ", headers.Select(kvp => $"{{{kvp.Key}: {string.Join(", ", kvp.Value)}}}"));

            private static async Task<string> ReadBodyFromRequest(HttpRequest request)
            {
                // Ensure the request's body can be read multiple times (for the next middlewares in the pipeline).
                request.EnableBuffering();

                using var streamReader = new StreamReader(request.Body, leaveOpen: true);
                var requestBody = await streamReader.ReadToEndAsync();

                // Reset the request's body stream position for next middleware in the pipeline.
                request.Body.Position = 0;
                return requestBody;
            }
        }
    }
