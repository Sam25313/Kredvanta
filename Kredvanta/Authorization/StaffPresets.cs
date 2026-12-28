namespace Kredvanta.Authorization;

public record StaffPreset(string Key, string Label, string Description, string[] Roles);

public static class StaffPresets
{
    public static readonly StaffPreset[] All =
    {
        new("loan-officer", "Loan officer",
            "Receives applications, handles intake review, assesses affordability, recommends applications, and prepares approved offers.",
            new[] { AppRoles.LoanOfficer }),

        new("kyc-officer", "KYC officer",
            "Reviews identity and supporting documents, records identity outcomes, and independently verifies employment details.",
            new[] { AppRoles.KycOfficer }),

        new("manager", "Credit manager",
            "Makes the final decision on recommended applications.",
            new[] { AppRoles.CreditManager }),

        new("finance", "Finance officer",
            "Records repayments and handles payment reversals.",
            new[] { AppRoles.FinanceOfficer }),

        new("disbursement", "Disbursement officer",
            "Reviews signed loan agreements and initiates and monitors loan payouts.",
            new[] { AppRoles.DisbursementOfficer }),

        new("auditor", "Auditor",
            "Read-only access to records and the audit log. Cannot be combined with other roles.",
            new[] { AppRoles.Auditor }),
    };

    public static string[] RolesFor(IEnumerable<string>? keys)
    {
        var chosen = (keys ?? Enumerable.Empty<string>()).ToList();
        return All.Where(p => chosen.Contains(p.Key))
                  .SelectMany(p => p.Roles).Distinct().ToArray();
    }

    public static IEnumerable<string> KeysFor(IEnumerable<string> roles)
    {
        var set = roles.ToHashSet();
        return All.Where(p => p.Roles.All(set.Contains)).Select(p => p.Key);
    }
}