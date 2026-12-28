namespace Kredvanta.Authorization;

public sealed class PasswordChangeRequiredMiddleware
{
    private static readonly PathString ChangePasswordPath = new("/Identity/Account/Manage/ChangePassword");
    private static readonly PathString SetPasswordPath = new("/Identity/Account/Manage/SetPassword");
    private static readonly PathString LogoutPath = new("/Identity/Account/Logout");
    private static readonly string[] StaticPaths = ["/css", "/js", "/lib", "/images", "/_content", "/favicon"];

    private readonly RequestDelegate _next;

    public PasswordChangeRequiredMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var mustChangePassword = context.User.HasClaim(
            ApplicationUserClaimsPrincipalFactory.MustChangePasswordClaimType, "true");
        if (!mustChangePassword || IsAllowedPath(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
        {
            context.Response.Redirect(ChangePasswordPath);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
    }

    private static bool IsAllowedPath(PathString path)
    {
        if (path.Equals(ChangePasswordPath, StringComparison.OrdinalIgnoreCase) ||
            path.Equals(SetPasswordPath, StringComparison.OrdinalIgnoreCase) ||
            path.Equals(LogoutPath, StringComparison.OrdinalIgnoreCase))
            return true;

        if (StaticPaths.Any(staticPath => path.StartsWithSegments(staticPath, StringComparison.OrdinalIgnoreCase)))
            return true;

        return Path.HasExtension(path.Value);
    }
}
