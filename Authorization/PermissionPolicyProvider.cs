using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace LibraryHub.API.Authorization;

public sealed class PermissionPolicyProvider
    : DefaultAuthorizationPolicyProvider
{
    private readonly ILogger<PermissionPolicyProvider> _logger;

    public PermissionPolicyProvider(
        IOptions<AuthorizationOptions> options,
        ILogger<PermissionPolicyProvider> logger)
        : base(options)
    {
        _logger = logger;
    }

    public override Task<AuthorizationPolicy?>
        GetPolicyAsync(string policyName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(policyName) ||
                !policyName.StartsWith(
                    HasPermissionAttribute.PolicyPrefix,
                    StringComparison.Ordinal))
            {
                return base.GetPolicyAsync(policyName);
            }

            var permissionName = policyName[
                HasPermissionAttribute.PolicyPrefix.Length..];

            var parts = permissionName.Split(':');

            if (parts.Length != 2 ||
                string.IsNullOrWhiteSpace(parts[0]) ||
                !Enum.TryParse<PermissionAction>(
                    parts[1],
                    ignoreCase: true,
                    out var action) ||
                !Enum.IsDefined(action))
            {
                // Invalid permission policies must deny access.
                return Task.FromResult<AuthorizationPolicy?>(
                    CreateDenyPolicy());
            }

            var menuCode = parts[0];

            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireClaim(
                    "must_change_password",
                    "false")
                .AddRequirements(
                    new PermissionRequirement(
                        menuCode,
                        action))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(
                policy);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error resolving authorization policy {PolicyName}.",
                policyName);
            return Task.FromResult<AuthorizationPolicy?>(
                CreateDenyPolicy());
        }
    }

    private static AuthorizationPolicy CreateDenyPolicy() =>
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireAssertion(_ => false)
            .Build();
}