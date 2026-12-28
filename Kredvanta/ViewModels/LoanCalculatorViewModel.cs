using Kredvanta.Services.Calculator;

namespace Kredvanta.ViewModels;

public sealed class LoanCalculatorViewModel
{
    public IReadOnlyList<LoanCalculatorProductOption> Products { get; init; } = [];
}
