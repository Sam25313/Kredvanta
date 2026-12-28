namespace Kredvanta.Authorization;

public sealed class AuditorReadOnlyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditorReadOnlyMiddleware> _logger;

    public AuditorReadOnlyMiddleware(RequestDelegate next, ILogger<AuditorReadOnlyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.IsInRole(AppRoles.Auditor) && IsWriteMethod(context.Request.Method) &&
            !IsCredentialManagementRequest(context.Request))
        {
            _logger.LogWarning("Blocked {Method} request for read-only Auditor {UserId} at {Path}.",
                context.Request.Method,
                context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Auditors have read-only access.", context.RequestAborted);
            return;
        }

        await _next(context);
    }

    private static bool IsWriteMethod(string method)
        => HttpMethods.IsPost(method) || HttpMethods.IsPut(method) ||
           HttpMethods.IsPatch(method) || HttpMethods.IsDelete(method);

    private static bool IsCredentialManagementRequest(HttpRequest request)
        => HttpMethods.IsPost(request.Method) &&
           (request.Path.Equals("/Identity/Account/Manage/ChangePassword", StringComparison.OrdinalIgnoreCase) ||
            request.Path.Equals("/Identity/Account/Manage/SetPassword", StringComparison.OrdinalIgnoreCase) ||
            request.Path.Equals("/Identity/Account/Logout", StringComparison.OrdinalIgnoreCase));
}
