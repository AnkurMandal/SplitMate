using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Api.Repositories;

namespace SplitMate.Api.Services;

public class SettlementService(
    ISettlementRepository settlements,
    BalanceService balanceService,
    GroupAccess groupAccess,
    ICurrentUser currentUser)
{
    public async Task<List<SettlementResponse>> GetForGroupAsync(int groupId)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        var groupSettlements = await settlements.GetForGroupAsync(groupId);
        return groupSettlements.Select(s => ToResponse(s, group)).ToList();
    }

    public async Task<SettlementResponse> CreateAsync(int groupId, CreateSettlementRequest request)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        var fromUserId = request.FromUserId!.Value;
        var toUserId = request.ToUserId!.Value;

        if (fromUserId == toUserId)
            throw new BadRequestException("A person cannot pay themselves.");

        if (group.Members.All(m => m.UserId != fromUserId) || group.Members.All(m => m.UserId != toUserId))
            throw new BadRequestException("Both people must be members of the group.");

        if (currentUser.Id != fromUserId && currentUser.Id != toUserId)
            throw new ForbiddenException("Only the payer or the receiver can mark a payment as settled.");

        Money.EnsureTwoDecimals(request.Amount!.Value);

        // Also stops the same payment being recorded twice, once by the payer and once by the receiver.
        var balances = await balanceService.CalculateAsync(group);
        var owed = Math.Max(0, -balances[fromUserId]);
        if (request.Amount > owed)
            throw new BadRequestException($"This payment is more than the payer still owes ({owed:0.00}).");

        var settlement = new Settlement
        {
            GroupId = groupId,
            FromUserId = fromUserId,
            ToUserId = toUserId,
            Amount = request.Amount.Value,
            SettledAt = DateTime.UtcNow
        };

        await settlements.AddAsync(settlement);
        return ToResponse(settlement, group);
    }

    private static SettlementResponse ToResponse(Settlement settlement, Group group)
    {
        var names = group.Members.ToDictionary(m => m.UserId, m => m.User.Name);

        return new SettlementResponse(
            settlement.Id,
            settlement.FromUserId,
            names[settlement.FromUserId],
            settlement.ToUserId,
            names[settlement.ToUserId],
            settlement.Amount,
            settlement.SettledAt);
    }
}
