using Kredvanta.Models.Common;

namespace Kredvanta.Models.Applications;

public enum BusinessFundingPaymentStatus
{
    Draft,
    Pending,
    Paid,
    Failed
}

public sealed class BusinessFundingReport : BaseEntity
{
    public string OwnerUserId { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string MpesaPhoneNumber { get; set; } = string.Empty;

    public decimal CashAvailable { get; set; }
    public decimal InventoryValue { get; set; }
    public decimal ReceivablesValue { get; set; }
    public decimal EquipmentValue { get; set; }
    public decimal CurrentPayables { get; set; }
    public decimal ExistingLoans { get; set; }
    public decimal StartupCosts { get; set; }
    public decimal MonthlyOperatingCosts { get; set; }
    public int OperatingReserveMonths { get; set; }
    public decimal OwnerContribution { get; set; }
    public string? StatementAssetsJson { get; set; }
    public string? StatementLiabilitiesJson { get; set; }
    public string? StatementIncomeJson { get; set; }
    public string? StatementExpensesJson { get; set; }

    public decimal FeeAmount { get; set; } = 50m;
    public BusinessFundingPaymentStatus PaymentStatus { get; set; } = BusinessFundingPaymentStatus.Pending;
    public string? CheckoutRequestId { get; set; }
    public string? MerchantRequestId { get; set; }
    public string? MpesaReceiptNumber { get; set; }
    public string? PaymentResult { get; set; }
    public DateTime PaymentStartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
}
