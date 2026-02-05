using System.Security;
using Hrithik.Security.Headers.Abstractions;
using Hrithik.Security.Headers.Models;
using Hrithik.Security.Headers.Options;
using Microsoft.Extensions.Options;

namespace Hrithik.Security.Headers.Internal
{
    /// <summary>
    /// Default implementation of <see cref="ISecurityHeadersValidator"/>
    /// responsible for enforcing configured security header rules.
    /// </summary>
    /// <remarks>
    /// This validator ensures that mandatory security headers are present
    /// and correctly populated before the request is allowed to proceed.
    ///
    /// Validation failures are treated as security violations and result
    /// in immediate request termination.
    /// </remarks>
    internal sealed class SecurityHeadersValidator : ISecurityHeadersValidator
    {
        private readonly SecurityHeadersOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityHeadersValidator"/> class.
        /// </summary>
        /// <param name="options">
        /// The configured <see cref="SecurityHeadersOptions"/> instance.
        /// </param>
        public SecurityHeadersValidator(IOptions<SecurityHeadersOptions> options)
        {
            _options = options.Value;
        }

        /// <summary>
        /// Validates the specified <see cref="SecurityHeaders"/> instance
        /// against configured enforcement rules.
        /// </summary>
        /// <param name="headers">
        /// The extracted security headers to validate.
        /// </param>
        /// <exception cref="SecurityException">
        /// Thrown when a required security header is missing or invalid.
        /// </exception>
        public void Validate(SecurityHeaders headers)
        {
            if (headers is null)
                throw new SecurityException("Security headers are missing.");

            ValidateCorrelationId(headers);
            ValidateIdempotencyKey(headers);
            ValidateTenant(headers);
            ValidateSignature(headers);
        }

        private void ValidateCorrelationId(SecurityHeaders headers)
        {
            if (_options.RequireCorrelationId &&
                string.IsNullOrWhiteSpace(headers.CorrelationId))
            {
                throw new SecurityException("Missing required header: X-Correlation-Id.");
            }
        }

        private void ValidateIdempotencyKey(SecurityHeaders headers)
        {
            if (_options.EnforceIdempotencyKey &&
                string.IsNullOrWhiteSpace(headers.IdempotencyKey))
            {
                throw new SecurityException("Missing required header: Idempotency-Key.");
            }
        }

        private void ValidateTenant(SecurityHeaders headers)
        {
            if (_options.EnforceTenant &&
                string.IsNullOrWhiteSpace(headers.TenantId))
            {
                throw new SecurityException("Missing required header: X-Tenant-Id.");
            }
        }

        private void ValidateSignature(SecurityHeaders headers)
        {
            if (_options.EnforceSignature &&
                string.IsNullOrWhiteSpace(headers.Signature))
            {
                throw new SecurityException("Missing required header: X-Signature.");
            }
        }
    }
}
