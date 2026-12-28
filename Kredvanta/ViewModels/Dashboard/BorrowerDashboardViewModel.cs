using Kredvanta.Models.Enums;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.ViewModels.Dashboard;

public class BorrowerDashboardViewModel
{
    public string BorrowerFirstName { get; set; } = string.Empty;
    public string BorrowerNumber { get; set; } = string.Empty;
    public bool CanStartApplication { get; set; }
    public int TotalApplications { get; set; }
    public int ActiveLoans { get; set; }
    public int PendingReview { get; set; }
    public int TopupApplications { get; set; }
    public decimal TotalOutstanding { get; set; }
    public List<RecentApplicationVm> RecentApplications { get; set; } = new();
    public List<DashboardProductVm> AvailableProducts { get; set; } = new();
    public List<UpcomingRepaymentVm> UpcomingRepayments { get; set; } = new();
    public Guid? StatementLoanId { get; set; }

    public class RecentApplicationVm
    {
        public Guid Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public LoanApplicationStatus Status { get; set; }
        public DateTime Date { get; set; }
    }

    public class DashboardProductVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal MinimumAmount { get; set; }
        public decimal MaximumAmount { get; set; }
        public decimal InterestRate { get; set; }
        public InterestRateBasis InterestRateBasis { get; set; }
        public InterestMethod InterestMethod { get; set; }
        public int MinimumTermPeriods { get; set; }
        public int MaximumTermPeriods { get; set; }
        public RepaymentFrequency RepaymentFrequency { get; set; }
    }

    public class UpcomingRepaymentVm
    {
        public Guid LoanId { get; set; }
        public string LoanNumber { get; set; } = string.Empty;
        public int InstallmentNumber { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal AmountDue { get; set; }
        public ScheduleStatus Status { get; set; }
    }
}
