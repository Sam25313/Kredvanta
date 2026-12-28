using Kredvanta.Models.Enums;
using Kredvanta.Services.Credit;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Services.Calculator;

public sealed record LoanCalculatorProductOption(
    Guid Id,
    string ProductName,
    decimal InterestRate,
    InterestRateBasis InterestRateBasis,
    InterestMethod InterestMethod,
    RepaymentFrequency RepaymentFrequency,
    decimal MinimumAmount,
    decimal MaximumAmount,
    int MinimumTermPeriods,
    int MaximumTermPeriods);

public sealed record LoanCalculatorScheduleRow(
    int Month,
    decimal OpeningBalance,
    decimal Interest,
    decimal Principal,
    decimal Instalment,
    decimal ClosingBalance);

public sealed record LoanCalculatorResult(
    Guid ProductId,
    string ProductName,
    decimal LoanAmount,
    decimal InterestRate,
    InterestRateBasis InterestRateBasis,
    InterestMethod InterestMethod,
    int RepaymentPeriodMonths,
    decimal MonthlyRepayment,
    decimal TotalInterest,
    decimal TotalAmountPayable,
    IReadOnlyList<LoanCalculatorScheduleRow> Schedule);

public sealed class LoanCalculatorValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}

public interface ILoanCalculatorService
{
    Task<IReadOnlyList<LoanCalculatorProductOption>> GetAvailableProductsAsync(
        CancellationToken cancellationToken = default);

    Task<LoanCalculatorResult> CalculateAsync(
        Guid productId,
        decimal amount,
        int termMonths,
        CancellationToken cancellationToken = default);

    ScheduleResult CalculateSchedule(
        decimal principal,
        decimal interestRate,
        InterestRateBasis rateBasis,
        int periods,
        RepaymentFrequency frequency,
        InterestMethod method,
        DateOnly firstDueDate);
}
