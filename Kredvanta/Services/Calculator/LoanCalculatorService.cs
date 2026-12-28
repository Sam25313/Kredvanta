using Kredvanta.Data;
using Kredvanta.Models.Products;
using Kredvanta.Services.Credit;
using Microsoft.EntityFrameworkCore;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Services.Calculator;

public sealed class LoanCalculatorService(ApplicationDbContext context) : ILoanCalculatorService
{
    public async Task<IReadOnlyList<LoanCalculatorProductOption>> GetAvailableProductsAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.LoanProducts
            .AsNoTracking()
            .Where(product => product.IsActive &&
                             product.IsAvailableForApplication &&
                             product.RepaymentFrequency == RepaymentFrequency.Monthly)
            .OrderBy(product => product.ProductName)
            .Select(product => new LoanCalculatorProductOption(
                product.Id,
                product.ProductName,
                product.InterestRate,
                product.InterestRateBasis,
                product.InterestMethod,
                product.RepaymentFrequency,
                product.MinimumAmount,
                product.MaximumAmount,
                product.MinimumTermPeriods,
                product.MaximumTermPeriods))
            .ToListAsync(cancellationToken);
    }

    public async Task<LoanCalculatorResult> CalculateAsync(
        Guid productId,
        decimal amount,
        int termMonths,
        CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty)
        {
            throw new LoanCalculatorValidationException("productId", "Please select a loan product.");
        }

        var product = await context.LoanProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate =>
                candidate.Id == productId &&
                candidate.IsActive &&
                candidate.IsAvailableForApplication &&
                candidate.RepaymentFrequency == RepaymentFrequency.Monthly,
                cancellationToken);

        if (product is null)
        {
            throw new LoanCalculatorValidationException(
                "productId", "Select an available loan product with monthly repayments.");
        }

        if (amount <= 0m)
        {
            throw new LoanCalculatorValidationException("amount", "Enter an amount greater than zero.");
        }

        if (amount < product.MinimumAmount || amount > product.MaximumAmount)
        {
            throw new LoanCalculatorValidationException(
                "amount",
                $"Enter an amount from KSh {product.MinimumAmount:N2} to KSh {product.MaximumAmount:N2}.");
        }

        if (termMonths < product.MinimumTermPeriods || termMonths > product.MaximumTermPeriods)
        {
            throw new LoanCalculatorValidationException(
                "termMonths",
                $"Enter a repayment period from {product.MinimumTermPeriods} to {product.MaximumTermPeriods} months.");
        }

        if (product.InterestRate < 0m)
        {
            throw new InvalidOperationException($"Loan product '{product.ProductCode}' has a negative interest rate.");
        }

        var schedule = CalculateSchedule(
            amount,
            product.InterestRate,
            product.InterestRateBasis,
            termMonths,
            product.RepaymentFrequency,
            product.InterestMethod,
            DateOnly.FromDateTime(DateTime.UtcNow));
        var rows = schedule.Lines.Select(row => new LoanCalculatorScheduleRow(
            row.Number,
            row.Balance + row.Principal,
            row.Interest,
            row.Principal,
            row.Total,
            row.Balance)).ToList();

        return new LoanCalculatorResult(
            product.Id,
            product.ProductName,
            amount,
            product.InterestRate,
            product.InterestRateBasis,
            product.InterestMethod,
            termMonths,
            schedule.RegularInstalment,
            schedule.TotalInterest,
            schedule.TotalRepayable,
            rows);
    }

    public ScheduleResult CalculateSchedule(
        decimal principal,
        decimal interestRate,
        InterestRateBasis rateBasis,
        int periods,
        RepaymentFrequency frequency,
        InterestMethod method,
        DateOnly firstDueDate)
    {
        if (principal <= 0m) throw new ArgumentOutOfRangeException(nameof(principal));
        if (interestRate < 0m) throw new ArgumentOutOfRangeException(nameof(interestRate));
        if (periods <= 0) throw new ArgumentOutOfRangeException(nameof(periods));
        if (!Enum.IsDefined(rateBasis)) throw new ArgumentOutOfRangeException(nameof(rateBasis));
        if (!Enum.IsDefined(frequency)) throw new ArgumentOutOfRangeException(nameof(frequency));
        if (!Enum.IsDefined(method)) throw new ArgumentOutOfRangeException(nameof(method));

        var periodsPerYear = ScheduleCalculator.PeriodsPerYear(frequency);
        var periodRate = rateBasis == InterestRateBasis.PerMonth
            ? interestRate / 100m * 12m / periodsPerYear
            : interestRate / 100m / periodsPerYear;
        var lines = method == InterestMethod.Flat
            ? CalculateFlatSchedule(principal, periodRate, periods, frequency, firstDueDate)
            : CalculateReducingSchedule(principal, periodRate, periods, frequency, firstDueDate);
        var totalInterest = lines.Sum(line => line.Interest);
        var totalRepayable = lines.Sum(line => line.Total);

        return new ScheduleResult(lines, totalInterest, totalRepayable, lines[0].Total);
    }

    private static List<ScheduleLine> CalculateFlatSchedule(
        decimal principal,
        decimal periodRate,
        int periods,
        RepaymentFrequency frequency,
        DateOnly firstDueDate)
    {
        var totalInterest = RoundMoney(principal * periodRate * periods);
        var regularPrincipal = RoundMoney(principal / periods);
        var regularInterest = RoundMoney(totalInterest / periods);
        var balance = principal;
        var interestRemaining = totalInterest;
        var lines = new List<ScheduleLine>(periods);

        for (var index = 1; index <= periods; index++)
        {
            var principalPaid = index == periods ? balance : Math.Min(balance, regularPrincipal);
            var interest = index == periods ? interestRemaining : regularInterest;
            balance = index == periods ? 0m : RoundMoney(balance - principalPaid);
            interestRemaining = RoundMoney(interestRemaining - interest);
            lines.Add(new ScheduleLine(index,
                ScheduleCalculator.DueDate(firstDueDate, frequency, index - 1),
                principalPaid,
                interest,
                RoundMoney(principalPaid + interest),
                balance));
        }

        return lines;
    }

    private static List<ScheduleLine> CalculateReducingSchedule(
        decimal principal,
        decimal periodRate,
        int periods,
        RepaymentFrequency frequency,
        DateOnly firstDueDate)
    {
        var payment = CalculateRegularInstalment(principal, periods, periodRate);
        var balance = principal;
        var lines = new List<ScheduleLine>(periods);

        for (var index = 1; index <= periods; index++)
        {
            var openingBalance = balance;
            var interest = RoundMoney(openingBalance * periodRate);
            var principalPaid = index == periods
                ? openingBalance
                : Math.Min(openingBalance, RoundMoney(payment - interest));

            if (principalPaid < 0m)
            {
                throw new InvalidOperationException("The calculated instalment does not cover the period interest.");
            }

            balance = index == periods ? 0m : RoundMoney(openingBalance - principalPaid);
            lines.Add(new ScheduleLine(index,
                ScheduleCalculator.DueDate(firstDueDate, frequency, index - 1),
                principalPaid,
                interest,
                RoundMoney(principalPaid + interest),
                balance));
        }

        return lines;
    }

    private static decimal CalculateRegularInstalment(decimal principal, int periods, decimal periodRate)
    {
        if (periodRate == 0m) return RoundMoney(principal / periods);

        var discountFactor = 1m;
        for (var index = 0; index < periods; index++)
        {
            discountFactor /= 1m + periodRate;
        }

        return RoundMoney(principal * periodRate / (1m - discountFactor));
    }

    private static decimal RoundMoney(decimal amount) =>
        decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
}
