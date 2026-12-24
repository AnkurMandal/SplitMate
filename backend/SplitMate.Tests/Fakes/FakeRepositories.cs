using SplitMate.Api.Entities;
using SplitMate.Api.Repositories;
using SplitMate.Api.Services;

namespace SplitMate.Tests.Fakes;

// These replace the real repositories. They keep data in a list, so the tests need no database and run fast.

public class FakeCurrentUser : ICurrentUser
{
    public int Id { get; set; }
}

public class FakeUserRepository : IUserRepository
{
    public List<User> Items { get; } = [];

    public Task<User?> GetByIdAsync(int id) => Task.FromResult(Items.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByEmailAsync(string email) => Task.FromResult(Items.FirstOrDefault(u => u.Email == email));

    public Task AddAsync(User user)
    {
        user.Id = Items.Count + 1;
        Items.Add(user);
        return Task.CompletedTask;
    }
}

public class FakeGroupRepository : IGroupRepository
{
    public List<Group> Items { get; } = [];

    public Task<List<Group>> GetForUserAsync(int userId) =>
        Task.FromResult(Items.Where(g => g.Members.Any(m => m.UserId == userId)).ToList());

    public Task<Group?> GetWithMembersAsync(int groupId) => Task.FromResult(Items.FirstOrDefault(g => g.Id == groupId));

    public Task AddAsync(Group group)
    {
        Items.Add(group);
        return Task.CompletedTask;
    }
}

public class FakeInvitationRepository : IInvitationRepository
{
    public List<GroupInvitation> Items { get; } = [];

    public Task<List<GroupInvitation>> GetPendingForEmailAsync(string email) =>
        Task.FromResult(Pending.Where(i => i.Email == email).ToList());

    public Task<List<GroupInvitation>> GetPendingForGroupAsync(int groupId) =>
        Task.FromResult(Pending.Where(i => i.Group.Id == groupId).ToList());

    public Task<GroupInvitation?> GetPendingAsync(int invitationId, string email) =>
        Task.FromResult(Pending.FirstOrDefault(i => i.Id == invitationId && i.Email == email));

    public Task AddAsync(GroupInvitation invitation)
    {
        invitation.Id = Items.Count + 1;
        Items.Add(invitation);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => Task.CompletedTask;

    private IEnumerable<GroupInvitation> Pending => Items.Where(i => i.Status == InvitationStatus.Pending);
}

public class FakeExpenseRepository : IExpenseRepository
{
    public List<Expense> Items { get; } = [];

    public Task<List<Expense>> GetForGroupAsync(int groupId) =>
        Task.FromResult(Items.Where(e => e.GroupId == groupId).ToList());

    public Task<List<Expense>> GetForMonthAsync(int groupId, int year, int month) =>
        Task.FromResult(Items.Where(e => e.GroupId == groupId && e.Date.Year == year && e.Date.Month == month).ToList());

    public Task AddAsync(Expense expense)
    {
        Items.Add(expense);
        return Task.CompletedTask;
    }
}

public class FakeSettlementRepository : ISettlementRepository
{
    public List<Settlement> Items { get; } = [];

    public Task<List<Settlement>> GetForGroupAsync(int groupId) =>
        Task.FromResult(Items.Where(s => s.GroupId == groupId).ToList());

    public Task AddAsync(Settlement settlement)
    {
        Items.Add(settlement);
        return Task.CompletedTask;
    }
}
