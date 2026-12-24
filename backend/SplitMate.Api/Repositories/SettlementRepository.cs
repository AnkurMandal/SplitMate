using Microsoft.EntityFrameworkCore;
using SplitMate.Api.Data;
using SplitMate.Api.Entities;

namespace SplitMate.Api.Repositories;

public interface ISettlementRepository
{
    Task<List<Settlement>> GetForGroupAsync(int groupId);
    Task AddAsync(Settlement settlement);
}

public class SettlementRepository(AppDbContext db) : ISettlementRepository
{
    public Task<List<Settlement>> GetForGroupAsync(int groupId) =>
        db.Settlements
            .AsNoTracking()
            .Where(s => s.GroupId == groupId)
            .OrderByDescending(s => s.SettledAt)
            .ToListAsync();

    public async Task AddAsync(Settlement settlement)
    {
        db.Settlements.Add(settlement);
        await db.SaveChangesAsync();
    }
}
