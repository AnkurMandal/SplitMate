using SplitMate.Api.Entities;
using SplitMate.Tests.Fakes;

namespace SplitMate.Tests.Services;

public class SummaryServiceTests
{
    private readonly TestFlat _flat = new();

    [Fact]
    public async Task GetMonthly_AddsUpByCategoryAndPerson()
    {
        await _flat.AddEqualExpenseAsync(900, TestFlat.Asha, [TestFlat.Asha, TestFlat.Ravi, TestFlat.Meera], ExpenseCategory.Rent);
        await _flat.AddEqualExpenseAsync(100, TestFlat.Ravi, [TestFlat.Asha, TestFlat.Ravi], ExpenseCategory.Groceries);
        await _flat.AddEqualExpenseAsync(50, TestFlat.Ravi, [TestFlat.Ravi], ExpenseCategory.Groceries);

        var summary = await _flat.SummaryService.GetMonthlyAsync(TestFlat.GroupId, 2026, 12);

        Assert.Equal(1050, summary.TotalSpent);
        Assert.Equal(
            [(ExpenseCategory.Rent, 900m), (ExpenseCategory.Groceries, 150m)],
            summary.ByCategory.Select(c => (c.Category, c.Amount)));
        Assert.Equal(
            [("Asha", 900m, 350m), ("Ravi", 150m, 400m), ("Meera", 0m, 300m)],
            summary.ByPerson.Select(p => (p.Name, p.Paid, p.Share)));
    }

    [Fact]
    public async Task GetMonthly_MonthWithoutExpenses_IsZero()
    {
        await _flat.AddEqualExpenseAsync(900, TestFlat.Asha, [TestFlat.Asha], date: "2026-11-30");

        var summary = await _flat.SummaryService.GetMonthlyAsync(TestFlat.GroupId, 2026, 12);

        Assert.Equal(0, summary.TotalSpent);
        Assert.Empty(summary.ByCategory);
    }
}
