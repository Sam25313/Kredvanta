using System.ComponentModel.DataAnnotations;
using Kredvanta.Models.Common;
using Kredvanta.Models.Identity;

namespace Kredvanta.Models.Repayments;

public class RepaymentReversal : BaseEntity
{
    public Guid RepaymentId { get; set; }
    public Repayment Repayment { get; set; } = null!;

    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    public DateTime ReversedAt { get; set; }

    public string ReversedByUserId { get; set; } = string.Empty;
    public ApplicationUser ReversedByUser { get; set; } = null!;
}
