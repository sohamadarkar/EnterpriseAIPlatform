using EnterpriseAI.Core;

namespace EnterpriseAI.Infrastructure;

public sealed class DemoAuthorizationService : IAuthorizationService
{
    public AuthSession CurrentSession { get; private set; } = new()
    {
        User = "demo.user",
        Role = "AIPlatformAdmin",
        Permissions = new[] { "Dashboard.Read", "Prompts.Run", "Knowledge.Search", "Audit.Read", "Approvals.Read", "Approvals.Decide", "Admin.Configure" }
    };

    public AuthSession Login(string user, string role)
    {
        CurrentSession = new AuthSession
        {
            User = string.IsNullOrWhiteSpace(user) ? "demo.user" : user,
            Role = string.IsNullOrWhiteSpace(role) ? "Viewer" : role,
            Permissions = GetPermissions(role)
        };

        return CurrentSession;
    }

    public bool HasPermission(string permission) =>
        CurrentSession.Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

    public string[] GetPermissions(string role) =>
        role switch
        {
            "Approver" => new[] { "Dashboard.Read", "Audit.Read", "Approvals.Read", "Approvals.Decide" },
            "Analyst" => new[] { "Dashboard.Read", "Prompts.Run", "Knowledge.Search", "Audit.Read" },
            "Viewer" => new[] { "Dashboard.Read", "Audit.Read" },
            _ => new[] { "Dashboard.Read", "Prompts.Run", "Knowledge.Search", "Audit.Read", "Approvals.Read", "Approvals.Decide", "Admin.Configure" }
        };
}
