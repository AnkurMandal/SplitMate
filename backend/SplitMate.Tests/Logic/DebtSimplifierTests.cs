using SplitMate.Api.Services;

namespace SplitMate.Tests.Logic;

public class DebtSimplifierTests
{
    [Fact]
    public void Simplify_EveryoneIsSettled_ReturnsNoPayments()
    {
        Assert.Empty(DebtSimplifier.Simplify(Balances(0, 0, 0)));
    }

    [Fact]
    public void Simplify_OnePersonOwes_ReturnsOnePayment()
    {
        // Person 2 is only a middleman and has a balance of zero, so they are not involved.
        var payment = Assert.Single(DebtSimplifier.Simplify(Balances(200, 0, -200)));

        Assert.Equal(new Payment(FromUserId: 3, ToUserId: 1, Amount: 200), payment);
    }

    [Fact]
    public void Simplify_TwoSeparateGroups_UsesFewerPaymentsThanMatchingTheBiggest()
    {
        // 5, -2, -3 and 4, -4 each add up to zero, so 2 + 1 = 3 payments are enough.
        // Only matching the biggest debt with the biggest credit would need 4.
        var balances = Balances(5, -2, -3, 4, -4);

        var payments = DebtSimplifier.Simplify(balances);

        Assert.Equal(3, payments.Count);
        AssertSettlesEveryone(balances, payments);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(30)] // More than 15 people takes the shorter path, without the full search.
    public void Simplify_RandomBalances_SettlesEveryoneWithAtMostOnePaymentLessThanPeople(int people)
    {
        var random = new Random(42); // A fixed seed gives the same numbers every time.
        var amounts = Enumerable.Range(0, people - 1).Select(_ => random.Next(-100_000, 100_000) / 100m).ToList();
        amounts.Add(-amounts.Sum()); // Balances always add up to zero.
        var balances = Balances([.. amounts]);

        var payments = DebtSimplifier.Simplify(balances);

        Assert.True(payments.Count <= people - 1);
        AssertSettlesEveryone(balances, payments);
    }

    // People are numbered 1, 2, 3...
    private static Dictionary<int, decimal> Balances(params decimal[] amounts) =>
        amounts.Select((amount, index) => (amount, index)).ToDictionary(x => x.index + 1, x => x.amount);

    private static void AssertSettlesEveryone(Dictionary<int, decimal> balances, List<Payment> payments)
    {
        var result = new Dictionary<int, decimal>(balances);
        foreach (var payment in payments)
        {
            Assert.True(payment.Amount > 0);
            result[payment.FromUserId] += payment.Amount;
            result[payment.ToUserId] -= payment.Amount;
        }

        Assert.All(result.Values, balance => Assert.Equal(0, balance));
    }
}
