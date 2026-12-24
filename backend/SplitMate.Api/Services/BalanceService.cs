using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Repositories;

namespace SplitMate.Api.Services;

public class BalanceService(
    IExpenseRepository expenses,
    ISettlementRepository settlements,
    GroupAccess groupAccess)
{
    public async Task<BalancesResponse> GetAsync(int groupId)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        var balances = await CalculateAsync(group);
        var names = group.Members.ToDictionary(m => m.UserId, m => m.User.Name);

        return new BalancesResponse(
            balances.Select(b => new MemberBalanceResponse(b.Key, names[b.Key], b.Value)).ToList(),
            DebtSimplifier.Simplify(balances)
                .Select(p => new PaymentResponse(p.FromUserId, names[p.FromUserId], p.ToUserId, names[p.ToUserId], p.Amount))
                .ToList());
    }

    // Balances are worked out fresh each time and never stored, so they cannot disagree with the expenses.
    public async Task<Dictionary<int, decimal>> CalculateAsync(Group group) =>
        BalanceCalculator.Calculate(
            group.Members.Select(m => m.UserId),
            await expenses.GetForGroupAsync(group.Id),
            await settlements.GetForGroupAsync(group.Id));
}
