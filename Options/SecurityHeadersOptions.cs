namespace Hrithik.Security.Headers.Options
{
    /// <summary>
    /// Represents configuration options that control how
    /// security headers are enforced and validated.
    /// </summary>
    public sealed class SecurityHeadersOptions
    {
        /// <summary>
        /// Gets or sets a value indicating whether a correlation identifier
        /// is required for all incoming requests.
        /// </summary>
        public bool RequireCorrelationId { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether missing correlation
        /// identifiers should be automatically generated.
        /// </summary>
        public bool GenerateIfMissing { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether an idempotency key
        /// must be present on incoming requests.
        /// </summary>
        public bool EnforceIdempotencyKey { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a tenant identifier
        /// must be present on incoming requests.
        /// </summary>
        public bool EnforceTenant { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a request signature
        /// must be present and validated.
        /// </summary>
        public bool EnforceSignature { get; set; }
    }
}
