using Kredvanta.Services.Audit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Kredvanta.Authorization;

public sealed class AuditingAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden || authorizeResult.Challenged)
        {
            var routeValues = context.Request.RouteValues;
            var entityId = new[] { "applicationId", "id", "documentId", "loanId", "repaymentId" }
                .Select(key => routeValues.TryGetValue(key, out var value) ? value?.ToString() : null)
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
            var entityName = routeValues["controller"]?.ToString()
                             ?? routeValues["page"]?.ToString()
                             ?? "Endpoint";
            var requiredRoles = policy.Requirements.OfType<RolesAuthorizationRequirement>()
                .SelectMany(requirement => requirement.AllowedRoles)
                .Distinct()
                .ToArray();

            var audit = context.RequestServices.GetRequiredService<IAuditService>();
            await audit.LogAsync(
                authorizeResult.Forbidden ? "AuthorizationDenied" : "AuthorizationChallenge",
                entityName,
                entityId,
                $"{context.Request.Method} {context.Request.Path} was {(authorizeResult.Forbidden ? "forbidden" : "challenged")}.",
                new
                {
                    context.Request.Method,
                    Path = context.Request.Path.Value,
                    RequiredRoles = requiredRoles
                },
                context.RequestAborted);
        }

        await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}
