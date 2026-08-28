using System.Security.Claims;
using HealthcareAPI.Repositories;

namespace HealthcareAPI.Middleware
{
    public class AuditLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public AuditLoggingMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, AuditLogRepository auditLogRepository)
        {
            await _next(context);

            if (context.Request.Path.StartsWithSegments("/api") && context.Request.Method != HttpMethod.Get.Method)
            {
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? userId = int.TryParse(userIdClaim, out var id) ? id : null;
                try
                {
                    auditLogRepository.Log(
                        userId: userId,
                        action: $"{context.Request.Method} {context.Request.Path}",
                        entityName: "HttpRequest",
                        entityId: context.Response.StatusCode.ToString(),
                        details: null,
                        ipAddress: context.Connection.RemoteIpAddress?.ToString());
                }
                catch { /* never let audit logging break the actual request */ }
            }
        }
    }
}
