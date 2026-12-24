using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Tests.Fakes;

namespace SplitMate.Tests.Services;

public class ExpenseServiceTests
{
    private readonly TestFlat _flat = new();

    [Fact]
    public async Task Create_EqualSplit_CalculatesShares()
    {
        await _flat.AddEqualExpenseAsync(100, TestFlat.Asha, [TestFlat.Asha, TestFlat.Ravi, TestFlat.Meera]);

        var expense = Assert.Single(_flat.Expenses.Items);
        Assert.Equal([33.34m, 33.33m, 33.33m], expense.Splits.Select(s => s.Amount));
    }

    [Fact]
    public async Task Create_CustomSplit_KeepsGivenShares()
    {
        await Create(100, SplitType.Custom, Split(TestFlat.Asha, 70), Split(TestFlat.Ravi, 30));

        var expense = Assert.Single(_flat.Expenses.Items);
        Assert.Equal([70m, 30m], expense.Splits.Select(s => s.Amount));
    }

    [Fact]
    public async Task Create_CustomSplitDoesNotAddUp_IsRefused()
    {
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Create(100, SplitType.Custom, Split(TestFlat.Asha, 70), Split(TestFlat.Ravi, 29.99m)));

        Assert.Contains("99.99", error.Message);
        Assert.Empty(_flat.Expenses.Items);
    }

    [Fact]
    public async Task Create_CustomSplitWithoutAmount_IsRefused()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => Create(100, SplitType.Custom, Split(TestFlat.Asha)));
    }

    [Fact]
    public async Task Create_PayerIsNotAMember_IsRefused()
    {
        await Assert.ThrowsAsync<BadRequestException>(() =>
            _flat.AddEqualExpenseAsync(100, paidBy: TestFlat.Zoya, [TestFlat.Asha]));
    }

    [Fact]
    public async Task Create_PersonInSplitIsNotAMember_IsRefused()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => Create(100, SplitType.Equal, Split(TestFlat.Zoya)));
    }

    [Fact]
    public async Task Create_SamePersonTwice_IsRefused()
    {
        await Assert.ThrowsAsync<BadRequestException>(() =>
            Create(100, SplitType.Equal, Split(TestFlat.Asha), Split(TestFlat.Asha)));
    }

    [Fact]
    public async Task Create_MoreThanTwoDecimals_IsRefused()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => Create(10.005m, SplitType.Equal, Split(TestFlat.Asha)));
    }

    private Task Create(decimal amount, SplitType splitType, params SplitRequest[] splits) =>
        _flat.ExpenseService.CreateAsync(TestFlat.GroupId, new CreateExpenseRequest
        {
            Title = "Groceries",
            Amount = amount,
            PaidByUserId = TestFlat.Asha,
            Date = new DateOnly(2026, 12, 1),
            Category = ExpenseCategory.Groceries,
            SplitType = splitType,
            Splits = [.. splits]
        });

    private static SplitRequest Split(int userId, decimal? amount = null) => new() { UserId = userId, Amount = amount };
}
