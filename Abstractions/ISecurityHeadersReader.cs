using Hrithik.Security.Headers.Models;
using Microsoft.AspNetCore.Http;

namespace Hrithik.Security.Headers.Abstractions
{
    /// <summary>
    /// Defines a contract for extracting and normalizing
    /// security-related HTTP headers from an incoming request.
    /// </summary>
    /// <remarks>
    /// Implementations are responsible for reading raw HTTP headers,
    /// applying normalization rules, and constructing a
    /// <see cref="SecurityHeaders"/> instance.
    /// </remarks>
    public interface ISecurityHeadersReader
    {
        /// <summary>
        /// Reads security-related headers from the specified HTTP context.
        /// </summary>
        /// <param name="context">
        /// The current <see cref="HttpContext"/> representing the incoming request.
        /// </param>
        /// <returns>
        /// A populated <see cref="SecurityHeaders"/> instance containing
        /// all recognized security headers.
        /// </returns>
        SecurityHeaders Read(HttpContext context);
    }
}
