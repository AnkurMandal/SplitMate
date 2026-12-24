using SplitMate.Api.Entities;
using SplitMate.Api.Services;

namespace SplitMate.Tests.Logic;

public class BalanceCalculatorTests
{
    private const int Asha = 1;
    private const int Ravi = 2;
    private const int Meera = 3;

    // Asha paid 300 for all three, so each share is 100.
    private readonly Expense _rent = new()
    {
        PaidByUserId = Asha,
        Amount = 300,
        Splits =
        [
            new ExpenseSplit { UserId = Asha, Amount = 100 },
            new ExpenseSplit { UserId = Ravi, Amount = 100 },
            new ExpenseSplit { UserId = Meera, Amount = 100 }
        ]
    };

    [Fact]
    public void Calculate_NoExpenses_EveryoneIsAtZero()
    {
        var balances = BalanceCalculator.Calculate([Asha, Ravi], [], []);

        Assert.Equal(0, balances[Asha]);
        Assert.Equal(0, balances[Ravi]);
    }

    [Fact]
    public void Calculate_OneExpense_PayerGetsBackWhatTheOthersOwe()
    {
        var balances = BalanceCalculator.Calculate([Asha, Ravi, Meera], [_rent], []);

        Assert.Equal(200, balances[Asha]);
        Assert.Equal(-100, balances[Ravi]);
        Assert.Equal(-100, balances[Meera]);
    }

    [Fact]
    public void Calculate_AfterSettlement_BothPeopleMoveTowardsZero()
    {
        var payment = new Settlement { FromUserId = Ravi, ToUserId = Asha, Amount = 60 };

        var balances = BalanceCalculator.Calculate([Asha, Ravi, Meera], [_rent], [payment]);

        Assert.Equal(140, balances[Asha]);
        Assert.Equal(-40, balances[Ravi]);
        Assert.Equal(-100, balances[Meera]);
    }
}
