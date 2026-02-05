using Hrithik.Security.Headers.Models;

namespace Hrithik.Security.Headers.Abstractions
{
    /// <summary>
    /// Defines a contract for validating extracted security headers.
    /// </summary>
    /// <remarks>
    /// Validators enforce security requirements such as mandatory headers,
    /// format checks, and cross-header consistency rules.
    /// </remarks>
    public interface ISecurityHeadersValidator
    {
        /// <summary>
        /// Validates the specified security headers instance.
        /// </summary>
        /// <param name="headers">
        /// The <see cref="SecurityHeaders"/> instance to validate.
        /// </param>
        /// <exception cref="System.Security.SecurityException">
        /// Thrown when validation fails due to missing or invalid headers.
        /// </exception>
        void Validate(SecurityHeaders headers);
    }
}
