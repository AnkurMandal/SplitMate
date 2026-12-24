using SplitMate.Api.Exceptions;
using SplitMate.Tests.Fakes;

namespace SplitMate.Tests.Services;

public class GroupAccessTests
{
    private readonly TestFlat _flat = new();

    [Fact]
    public async Task GetMyGroup_Member_ReturnsGroup()
    {
        var group = await _flat.GroupAccess.GetMyGroupAsync(TestFlat.GroupId);

        Assert.Equal("Flat 12", group.Name);
    }

    [Fact]
    public async Task GetMyGroup_Outsider_GetsSameErrorAsForMissingGroup()
    {
        _flat.CurrentUser.Id = TestFlat.Zoya;

        var notMine = await Assert.ThrowsAsync<NotFoundException>(() => _flat.GroupAccess.GetMyGroupAsync(TestFlat.GroupId));
        var missing = await Assert.ThrowsAsync<NotFoundException>(() => _flat.GroupAccess.GetMyGroupAsync(999));

        Assert.Equal(missing.Message, notMine.Message);
    }

    [Fact]
    public async Task EveryGroupFeature_Outsider_IsRefused()
    {
        _flat.CurrentUser.Id = TestFlat.Zoya;

        await Assert.ThrowsAsync<NotFoundException>(() => _flat.ExpenseService.GetForGroupAsync(TestFlat.GroupId));
        await Assert.ThrowsAsync<NotFoundException>(() => _flat.BalanceService.GetAsync(TestFlat.GroupId));
        await Assert.ThrowsAsync<NotFoundException>(() => _flat.SettlementService.GetForGroupAsync(TestFlat.GroupId));
        await Assert.ThrowsAsync<NotFoundException>(() => _flat.SummaryService.GetMonthlyAsync(TestFlat.GroupId, 2026, 12));
    }
}
