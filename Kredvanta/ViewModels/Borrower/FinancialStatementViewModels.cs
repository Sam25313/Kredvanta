using System.ComponentModel.DataAnnotations;
using Kredvanta.Models.Applications;

namespace Kredvanta.ViewModels.Borrower;

public sealed class FinancialStatementLineInput
{
    [Required, StringLength(120)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Amount { get; set; }
}

public sealed class FinancialStatementInput
{
    [Required, StringLength(150)]
    [Display(Name = "Business name")]
    public string BusinessName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Display(Name = "M-Pesa number")]
    public string MpesaPhoneNumber { get; set; } = string.Empty;

    [MinLength(1), MaxLength(50)]
    public List<FinancialStatementLineInput> Assets { get; set; } = [new()];

    [MaxLength(50)]
    public List<FinancialStatementLineInput> Liabilities { get; set; } = [];

    [MinLength(1), MaxLength(50)]
    public List<FinancialStatementLineInput> Income { get; set; } = [new()];

    [MaxLength(50)]
    public List<FinancialStatementLineInput> Expenses { get; set; } = [];
}

public sealed record FinancialStatementLine(string Description, decimal Amount);

public sealed class FinancialStatementPreviewViewModel
{
    public Guid Id { get; init; }
    public string BusinessName { get; init; } = string.Empty;
    public IReadOnlyList<FinancialStatementLine> Assets { get; init; } = [];
    public IReadOnlyList<FinancialStatementLine> Liabilities { get; init; } = [];
    public IReadOnlyList<FinancialStatementLine> Income { get; init; } = [];
    public IReadOnlyList<FinancialStatementLine> Expenses { get; init; } = [];
    public decimal TotalAssets => Assets.Sum(item => item.Amount);
    public decimal TotalLiabilities => Liabilities.Sum(item => item.Amount);
    public decimal Equity => TotalAssets - TotalLiabilities;
    public decimal TotalIncome => Income.Sum(item => item.Amount);
    public decimal TotalExpenses => Expenses.Sum(item => item.Amount);
    public decimal NetProfitOrLoss => TotalIncome - TotalExpenses;
    public decimal FeeAmount { get; init; }
    public BusinessFundingPaymentStatus PaymentStatus { get; init; }
    public string? PaymentResult { get; init; }
    public string? ReceiptNumber { get; init; }
}
