using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Api.Repositories;

namespace SplitMate.Api.Services;

public class GroupService(
    IGroupRepository groups,
    IInvitationRepository invitations,
    IUserRepository users,
    GroupAccess groupAccess,
    ICurrentUser currentUser)
{
    public async Task<List<GroupSummaryResponse>> GetMyGroupsAsync()
    {
        var myGroups = await groups.GetForUserAsync(currentUser.Id);
        return myGroups.Select(g => new GroupSummaryResponse(g.Id, g.Name, g.Members.Count)).ToList();
    }

    public async Task<GroupDetailsResponse> GetAsync(int groupId)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        var pending = await invitations.GetPendingForGroupAsync(groupId);
        return ToDetails(group, pending);
    }

    public async Task<GroupDetailsResponse> CreateAsync(CreateGroupRequest request)
    {
        var user = await users.GetByIdAsync(currentUser.Id)
            ?? throw new UnauthorizedException("User not found.");

        var now = DateTime.UtcNow;
        var group = new Group
        {
            Name = request.Name.Trim(),
            CreatedByUserId = user.Id,
            CreatedAt = now,
            Members = [new GroupMember { User = user, JoinedAt = now }]
        };

        await groups.AddAsync(group);
        return ToDetails(group, []);
    }

    private static GroupDetailsResponse ToDetails(Group group, List<GroupInvitation> pending) => new(
        group.Id,
        group.Name,
        group.Members.Select(m => new MemberResponse(m.UserId, m.User.Name, m.User.Email)).ToList(),
        pending.Select(i => i.Email).ToList());
}
