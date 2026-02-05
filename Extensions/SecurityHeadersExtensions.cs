using Hrithik.Security.Headers.Abstractions;
using Hrithik.Security.Headers.Internal;
using Hrithik.Security.Headers.Middleware;
using Hrithik.Security.Headers.Options;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Hrithik.Security.Headers.Extensions
{
    /// <summary>
    /// Provides extension methods for registering and enabling
    /// security header processing.
    /// </summary>
    public static class SecurityHeadersExtensions
    {
        /// <summary>
        /// Registers services required for security header extraction
        /// and validation.
        /// </summary>
        public static IServiceCollection AddSecurityHeaders(
            this IServiceCollection services,
            Action<SecurityHeadersOptions>? configure = null)
        {
            if (configure != null)
                services.Configure(configure);

            services.AddSingleton<ISecurityHeadersReader, SecurityHeadersReader>();
            services.AddSingleton<ISecurityHeadersValidator, SecurityHeadersValidator>();

            return services;
        }

        /// <summary>
        /// Adds the security headers middleware to the application pipeline.
        /// </summary>
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SecurityHeadersMiddleware>();
        }
    }
}
