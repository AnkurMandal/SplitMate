using SplitMate.Api.Dtos;
using SplitMate.Api.Exceptions;
using SplitMate.Tests.Fakes;

namespace SplitMate.Tests.Services;

public class SettlementServiceTests
{
    private readonly TestFlat _flat = new();

    [Theory]
    [InlineData(TestFlat.Ravi)] // the payer
    [InlineData(TestFlat.Asha)] // the receiver
    public async Task Create_PayerOrReceiver_ClearsTheDebt(int recordedBy)
    {
        await RaviOwesAsha100();
        _flat.CurrentUser.Id = recordedBy;

        await Settle(TestFlat.Ravi, TestFlat.Asha, 100);

        var balances = await _flat.BalanceService.GetAsync(TestFlat.GroupId);
        Assert.Empty(balances.Payments);
        Assert.All(balances.Members, m => Assert.Equal(0, m.Balance));
    }

    [Fact]
    public async Task Create_ThirdPerson_IsRefused()
    {
        await RaviOwesAsha100();
        _flat.CurrentUser.Id = TestFlat.Meera;

        await Assert.ThrowsAsync<ForbiddenException>(() => Settle(TestFlat.Ravi, TestFlat.Asha, 100));
    }

    [Fact]
    public async Task Create_MoreThanOwed_IsRefused()
    {
        await RaviOwesAsha100();

        await Assert.ThrowsAsync<BadRequestException>(() => Settle(TestFlat.Ravi, TestFlat.Asha, 100.01m));
        Assert.Empty(_flat.Settlements.Items);
    }

    [Fact]
    public async Task Create_SamePaymentTwice_SecondIsRefused()
    {
        await RaviOwesAsha100();
        await Settle(TestFlat.Ravi, TestFlat.Asha, 100);

        await Assert.ThrowsAsync<BadRequestException>(() => Settle(TestFlat.Ravi, TestFlat.Asha, 100));
        Assert.Single(_flat.Settlements.Items);
    }

    [Fact]
    public async Task Create_PayingYourself_IsRefused()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => Settle(TestFlat.Asha, TestFlat.Asha, 10));
    }

    private Task RaviOwesAsha100() => _flat.AddEqualExpenseAsync(100, TestFlat.Asha, [TestFlat.Ravi]);

    private Task Settle(int from, int to, decimal amount) =>
        _flat.SettlementService.CreateAsync(
            TestFlat.GroupId,
            new CreateSettlementRequest { FromUserId = from, ToUserId = to, Amount = amount });
}
