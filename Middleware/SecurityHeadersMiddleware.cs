using Hrithik.Security.Headers.Abstractions;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net.Http;

namespace Hrithik.Security.Headers.Middleware
{
    /// <summary>
    /// ASP.NET Core middleware that extracts, validates,
    /// and attaches security headers to the current request context.
    /// </summary>
    public sealed class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityHeadersMiddleware"/> class.
        /// </summary>
        /// <param name="next">
        /// The next middleware in the request processing pipeline.
        /// </param>
        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Processes the incoming HTTP request.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <param name="reader">The security headers reader.</param>
        /// <param name="validator">The security headers validator.</param>
        public async Task InvokeAsync(
    HttpContext context,
    ISecurityHeadersReader reader,
    ISecurityHeadersValidator validator)
        {
            // 🚫 Skip Swagger & OpenAPI endpoints
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/v3/swagger") ||
                context.Request.Path.StartsWithSegments("/swagger/index.html") ||
                context.Request.Path.StartsWithSegments("/dev") ||
                context.Request.Path.StartsWithSegments("/health"))
            {
                await _next(context);
                return;
            }

            var headers = reader.Read(context);
            validator.Validate(headers);

            context.Items["SecurityHeaders"] = headers;

            await _next(context);
        }

    }
}
