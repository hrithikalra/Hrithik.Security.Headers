namespace Hrithik.Security.Headers.Models
{
    /// <summary>
    /// Represents a strongly-typed, normalized view of all
    /// security-relevant HTTP headers extracted from an incoming request.
    /// </summary>
    /// <remarks>
    /// This model acts as a single source of truth for downstream components
    /// such as audit logging, idempotency enforcement, request signing,
    /// correlation, and multi-tenant authorization.
    ///
    /// Instances of this class are typically created by
    /// <see cref="Abstractions.ISecurityHeadersReader"/> and stored in
    /// <c>HttpContext.Items</c> for the lifetime of the request.
    /// </remarks>
    public sealed class SecurityHeaders
    {
        /// <summary>
        /// Gets the correlation identifier used to trace a request
        /// across multiple services and infrastructure boundaries.
        /// </summary>
        /// <remarks>
        /// Commonly mapped to the <c>X-Correlation-Id</c> HTTP header.
        /// This value should remain constant across all downstream calls
        /// initiated as part of the same logical request.
        /// </remarks>
        public string? CorrelationId { get; init; }

        /// <summary>
        /// Gets the unique identifier of the current request instance.
        /// </summary>
        /// <remarks>
        /// Typically mapped to the <c>X-Request-Id</c> HTTP header.
        /// This identifier is expected to be unique per request and is
        /// primarily used for diagnostics and troubleshooting.
        /// </remarks>
        public string? RequestId { get; init; }

        /// <summary>
        /// Gets the idempotency key used to prevent duplicate
        /// processing of the same client request.
        /// </summary>
        /// <remarks>
        /// Commonly mapped to the <c>X-Idempotency-Key</c> HTTP header.
        /// This value is critical in financial and payment systems where
        /// retrying a request must not cause duplicate side effects.
        /// </remarks>
        public string? IdempotencyKey { get; init; }

        /// <summary>
        /// Gets the API key used to authenticate the calling client or service.
        /// </summary>
        /// <remarks>
        /// Typically sourced from the <c>X-API-Key</c> HTTP header.
        /// This value may represent a service account, partner integration,
        /// or internal system identity.
        /// </remarks>
        public string? ApiKey { get; init; }

        /// <summary>
        /// Gets the tenant identifier associated with the current request.
        /// </summary>
        /// <remarks>
        /// Commonly mapped to the <c>X-Tenant-Id</c> HTTP header.
        /// This value is essential in multi-tenant systems to enforce
        /// data isolation and authorization boundaries.
        /// </remarks>
        public string? TenantId { get; init; }

        /// <summary>
        /// Gets the identifier of the actor performing the request.
        /// </summary>
        /// <remarks>
        /// The actor may represent an end user, a system account,
        /// or an automated process.
        /// Typically sourced from the <c>X-Actor-Id</c> HTTP header
        /// or derived from authentication tokens such as JWTs.
        /// </remarks>
        public string? ActorId { get; init; }

        /// <summary>
        /// Gets the IP address of the original client initiating the request.
        /// </summary>
        /// <remarks>
        /// This value may be derived from the network connection or
        /// forwarded headers such as <c>X-Forwarded-For</c> when
        /// the application is deployed behind proxies or load balancers.
        /// </remarks>
        public string? ClientIp { get; init; }

        /// <summary>
        /// Gets the cryptographic signature associated with the request.
        /// </summary>
        /// <remarks>
        /// Typically mapped to the <c>X-Signature</c> HTTP header.
        /// This value is used in request signing mechanisms to verify
        /// request integrity and authenticity.
        /// </remarks>
        public string? Signature { get; init; }
    }
}
