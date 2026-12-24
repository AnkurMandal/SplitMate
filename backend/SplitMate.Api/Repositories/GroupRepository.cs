using Microsoft.EntityFrameworkCore;
using SplitMate.Api.Data;
using SplitMate.Api.Entities;

namespace SplitMate.Api.Repositories;

public interface IGroupRepository
{
    Task<List<Group>> GetForUserAsync(int userId);
    Task<Group?> GetWithMembersAsync(int groupId);
    Task AddAsync(Group group);
}

public class GroupRepository(AppDbContext db) : IGroupRepository
{
    public Task<List<Group>> GetForUserAsync(int userId) =>
        db.Groups
            .AsNoTracking()
            .Include(g => g.Members)
            .Where(g => g.Members.Any(m => m.UserId == userId))
            .OrderBy(g => g.Name)
            .ToListAsync();

    public Task<Group?> GetWithMembersAsync(int groupId) =>
        db.Groups
            .Include(g => g.Members)
            .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(g => g.Id == groupId);

    public async Task AddAsync(Group group)
    {
        db.Groups.Add(group);
        await db.SaveChangesAsync();
    }
}
