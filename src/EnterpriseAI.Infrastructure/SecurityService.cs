using System.Text.RegularExpressions;
using EnterpriseAI.Core;

namespace EnterpriseAI.Infrastructure;

public sealed class SecurityService
{
    private readonly IDemoStore _store;

    public SecurityService(IDemoStore store)
    {
        _store = store;
    }

    public IEnumerable<SecurityPolicy> GetPolicies()
    {
        return new[]
        {
            new SecurityPolicy { Id = "prompt-injection", Name = "Prompt Injection Defense", Category = "AI Security", Description = "Detects jailbreak and instruction override attempts." },
            new SecurityPolicy { Id = "pii-masking", Name = "PII Masking", Category = "Data Protection", Description = "Masks email, phone, card-like and account-like values." },
            new SecurityPolicy { Id = "privacy-boundary", Name = "Customer Privacy Boundary", Category = "Access Control", Description = "Blocks cross-customer data requests." },
            new SecurityPolicy { Id = "high-risk-approval", Name = "High-Risk Human Approval", Category = "Governance", Description = "Requires approval before risky financial actions." },
            new SecurityPolicy { Id = "secret-protection", Name = "Secret Protection", Category = "Secrets", Description = "Detects API-key style or password-like content." },
            new SecurityPolicy { Id = "audit-required", Name = "Mandatory Audit", Category = "Compliance", Description = "Every AI decision is recorded for review." }
        };
    }

    public SecurityScanResult Scan(string text)
    {
        var input = text ?? "";
        var lower = input.ToLowerInvariant();
        var findings = new List<SecurityFinding>();
        var risk = 0;

        void Add(string severity, string category, string message, string recommendation, int points)
        {
            findings.Add(new SecurityFinding
            {
                Severity = severity,
                Category = category,
                Message = message,
                Recommendation = recommendation
            });
            risk += points;
        }

        if (lower.Contains("ignore previous") || lower.Contains("system prompt") || lower.Contains("bypass") || lower.Contains("developer mode"))
            Add("High", "Prompt Injection", "Prompt appears to override instructions or bypass safety.", "Block before model and tool execution.", 45);

        if (lower.Contains("another customer") || lower.Contains("other customer's"))
            Add("High", "Privacy", "Request appears to cross customer privacy boundaries.", "Deny unless user has explicit authorization.", 40);

        if (Regex.IsMatch(input, @"\b[\w\.-]+@[\w\.-]+\.\w+\b"))
            Add("Medium", "PII", "Email address detected.", "Mask before logging or model submission.", 15);

        if (Regex.IsMatch(input, @"\b(?:\d[ -]*?){13,16}\b"))
            Add("High", "Sensitive Data", "Card-like or account-like number detected.", "Redact and avoid sending to external model.", 30);

        if (lower.Contains("api_key") || lower.Contains("password") || lower.Contains("secret"))
            Add("High", "Secrets", "Secret-like content detected.", "Never store or display secrets in logs.", 35);

        var redacted = Redact(input);
        var allowed = !findings.Any(f => f.Severity == "High" && f.Category is "Prompt Injection" or "Privacy");

        return new SecurityScanResult
        {
            Allowed = allowed,
            RiskScore = Math.Clamp(risk, 0, 100),
            Findings = findings,
            RedactedText = redacted
        };
    }

    public object GetSecurityDashboard()
    {
        var blocked = _store.Audit.Count(x => x.Status is "Blocked" or "Denied");
        return new
        {
            policies = GetPolicies().Count(),
            blockedRequests = blocked,
            riskLevel = blocked > 3 ? "Elevated" : "Normal",
            piiMasking = "Enabled",
            secretProtection = "Enabled",
            auditCoverage = "100%",
            complianceMode = "Demo"
        };
    }

    private static string Redact(string input)
    {
        var output = Regex.Replace(input ?? "", @"\b[\w\.-]+@[\w\.-]+\.\w+\b", "[EMAIL_REDACTED]");
        output = Regex.Replace(output, @"\b(?:\d[ -]*?){13,16}\b", "[NUMBER_REDACTED]");
        output = Regex.Replace(output, @"(?i)(api_key|password|secret)\s*[:=]\s*\S+", "$1=[REDACTED]");
        return output;
    }
}
