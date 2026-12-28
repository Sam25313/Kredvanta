using System.ComponentModel.DataAnnotations;
using Kredvanta.Models.Repayments;

namespace Kredvanta.ViewModels.Borrower;

public sealed class MpesaRepaymentInput
{
    [Range(typeof(decimal), "1", "9999999999999999.99")]
    public decimal Amount { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "M-Pesa phone number")]
    public string PhoneNumber { get; set; } = string.Empty;
}

public sealed class MpesaRepaymentStatusViewModel
{
    public Guid AttemptId { get; init; }
    public MpesaRepaymentAttemptStatus Status { get; init; }
    public string? Message { get; init; }
    public string? ReceiptNumber { get; init; }
    public bool IsComplete => Status is MpesaRepaymentAttemptStatus.Paid or MpesaRepaymentAttemptStatus.Failed or MpesaRepaymentAttemptStatus.TimedOut;
}
