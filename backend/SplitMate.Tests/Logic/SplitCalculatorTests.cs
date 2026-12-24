using SplitMate.Api.Services;

namespace SplitMate.Tests.Logic;

public class SplitCalculatorTests
{
    [Fact]
    public void SplitEqually_AmountDividesExactly_GivesEqualShares()
    {
        Assert.Equal([30m, 30m, 30m], SplitCalculator.SplitEqually(90m, 3));
    }

    [Fact]
    public void SplitEqually_AmountDoesNotDivide_GivesExtraPaiseToFirstPeople()
    {
        Assert.Equal([33.34m, 33.33m, 33.33m], SplitCalculator.SplitEqually(100m, 3));
    }

    [Theory]
    [InlineData(0.01, 3)]
    [InlineData(100, 7)]
    [InlineData(999.99, 6)]
    [InlineData(10_000_000, 9)]
    public void SplitEqually_AnyAmount_SharesAddUpAndDifferByAtMostOnePaisa(decimal amount, int people)
    {
        var shares = SplitCalculator.SplitEqually(amount, people);

        Assert.Equal(people, shares.Count);
        Assert.Equal(amount, shares.Sum());
        Assert.True(shares.Max() - shares.Min() <= 0.01m);
    }
}
