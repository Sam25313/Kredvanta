using Kredvanta.Models.Common;
using Kredvanta.Models.Loans;

namespace Kredvanta.Models.Repayments;

public enum MpesaRepaymentAttemptStatus
{
    Pending,
    Paid,
    Failed,
    TimedOut
}

public sealed class MpesaRepaymentAttempt : BaseEntity
{
    public Guid LoanId { get; set; }
    public Loan Loan { get; set; } = null!;
    public string BorrowerUserId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string? CheckoutRequestId { get; set; }
    public string? MerchantRequestId { get; set; }
    public string? MpesaReceiptNumber { get; set; }
    public int? ResultCode { get; set; }
    public string? ResultDescription { get; set; }
    public MpesaRepaymentAttemptStatus Status { get; set; } = MpesaRepaymentAttemptStatus.Pending;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}
