using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Services.Credit;

public record ScheduleLine(int Number, DateOnly DueDate, decimal Principal, decimal Interest, decimal Total, decimal Balance);

public record ScheduleResult(IReadOnlyList<ScheduleLine> Lines, decimal TotalInterest,
                             decimal TotalRepayable, decimal RegularInstalment);

public static class ScheduleCalculator
{
    public static int PeriodsPerYear(RepaymentFrequency frequency) => frequency switch
    {
        RepaymentFrequency.Weekly => 52,
        RepaymentFrequency.BiWeekly => 26,
        _ => 12
    };

    public static DateOnly DueDate(DateOnly first, RepaymentFrequency frequency, int index) => frequency switch
    {
        RepaymentFrequency.Weekly => first.AddDays(7 * index),
        RepaymentFrequency.BiWeekly => first.AddDays(14 * index),
        _ => first.AddMonths(index)
    };
}