using Microsoft.EntityFrameworkCore;
using SplitMate.Api.Data;
using SplitMate.Api.Entities;

namespace SplitMate.Api.Repositories;

public interface IInvitationRepository
{
    Task<List<GroupInvitation>> GetPendingForEmailAsync(string email);
    Task<List<GroupInvitation>> GetPendingForGroupAsync(int groupId);
    Task<GroupInvitation?> GetPendingAsync(int invitationId, string email);
    Task AddAsync(GroupInvitation invitation);
    Task SaveChangesAsync();
}

public class InvitationRepository(AppDbContext db) : IInvitationRepository
{
    public Task<List<GroupInvitation>> GetPendingForEmailAsync(string email) =>
        db.GroupInvitations
            .AsNoTracking()
            .Include(i => i.Group)
            .Include(i => i.InvitedByUser)
            .Where(i => i.Email == email && i.Status == InvitationStatus.Pending)
            .ToListAsync();

    public Task<List<GroupInvitation>> GetPendingForGroupAsync(int groupId) =>
        db.GroupInvitations
            .AsNoTracking()
            .Where(i => i.GroupId == groupId && i.Status == InvitationStatus.Pending)
            .ToListAsync();

    public Task<GroupInvitation?> GetPendingAsync(int invitationId, string email) =>
        db.GroupInvitations
            .Include(i => i.Group)
            .FirstOrDefaultAsync(i =>
                i.Id == invitationId && i.Email == email && i.Status == InvitationStatus.Pending);

    public async Task AddAsync(GroupInvitation invitation)
    {
        db.GroupInvitations.Add(invitation);
        await db.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
