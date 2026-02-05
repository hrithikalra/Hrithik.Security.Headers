using Hrithik.Security.Headers.Abstractions;
using Hrithik.Security.Headers.Models;
using Microsoft.AspNetCore.Http;

namespace Hrithik.Security.Headers.Internal
{
    /// <summary>
    /// Default implementation of <see cref="ISecurityHeadersReader"/>.
    /// </summary>
    internal sealed class SecurityHeadersReader : ISecurityHeadersReader
    {
        /// <inheritdoc />
        public SecurityHeaders Read(HttpContext context)
        {
            var headers = context.Request.Headers;

            return new SecurityHeaders
            {
                CorrelationId = headers["X-Correlation-Id"].FirstOrDefault(),
                RequestId = headers["X-Request-Id"].FirstOrDefault(),
                IdempotencyKey = headers["Idempotency-Key"].FirstOrDefault(),
                ApiKey = headers["X-API-Key"].FirstOrDefault(),
                TenantId = headers["X-Tenant-Id"].FirstOrDefault(),
                ActorId = headers["X-Actor-Id"].FirstOrDefault(),
                Signature = headers["X-Signature"].FirstOrDefault(),
                ClientIp = context.Connection.RemoteIpAddress?.ToString()
            };
        }
    }
}
