using System.Reflection.Metadata;

namespace Kredvanta.Authorization;

public static class AppRoles
{
    public const string Administrator = "Administrator";
    public const string Borrower = "Borrower";
    public const string KycOfficer = "KYCOfficer";
    public const string CreditManager = "CreditManager";
    public const string LoanOfficer = "LoanOfficer";
    public const string FinanceOfficer = "FinanceOfficer";
    public const string DisbursementOfficer = "DisbursementOfficer";
    public const string Auditor = "Auditor";

    public static readonly string[] All =
    {
        Administrator, Borrower, KycOfficer, CreditManager,
        LoanOfficer, FinanceOfficer, DisbursementOfficer, Auditor
    };

    // Staff who may read a case

    public static readonly string[] CaseReaders =
    {
        Administrator, KycOfficer, CreditManager, LoanOfficer, Auditor
    };

    public static readonly string[] StaffMembers =
    {
        Administrator, KycOfficer, CreditManager, LoanOfficer,
        FinanceOfficer, DisbursementOfficer, Auditor
    };
}
