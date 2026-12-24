using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Api.Repositories;

namespace SplitMate.Api.Services;

public class InvitationService(
    IInvitationRepository invitations,
    IUserRepository users,
    GroupAccess groupAccess,
    ICurrentUser currentUser)
{
    public async Task<InvitationResponse> InviteAsync(int groupId, InviteRequest request)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        var email = request.Email.Trim().ToLowerInvariant();

        if (group.Members.Any(m => m.User.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            throw new ConflictException("This person is already in the group.");

        var pending = await invitations.GetPendingForGroupAsync(groupId);
        if (pending.Any(i => i.Email == email))
            throw new ConflictException("This person already has a pending invitation.");

        var inviter = group.Members.First(m => m.UserId == currentUser.Id).User;
        var invitation = new GroupInvitation
        {
            Group = group,
            InvitedByUser = inviter,
            Email = email,
            Status = InvitationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await invitations.AddAsync(invitation);
        return ToResponse(invitation);
    }

    public async Task<List<InvitationResponse>> GetMineAsync()
    {
        var user = await GetCurrentUserAsync();
        var pending = await invitations.GetPendingForEmailAsync(user.Email);
        return pending.Select(ToResponse).ToList();
    }

    public async Task AcceptAsync(int invitationId)
    {
        var user = await GetCurrentUserAsync();
        var invitation = await GetMyInvitationAsync(invitationId, user);

        // Both changes are saved by one SaveChanges call, so either both happen or neither does.
        invitation.Status = InvitationStatus.Accepted;
        invitation.Group.Members.Add(new GroupMember { UserId = user.Id, JoinedAt = DateTime.UtcNow });
        await invitations.SaveChangesAsync();
    }

    public async Task DeclineAsync(int invitationId)
    {
        var user = await GetCurrentUserAsync();
        var invitation = await GetMyInvitationAsync(invitationId, user);

        invitation.Status = InvitationStatus.Declined;
        await invitations.SaveChangesAsync();
    }

    private async Task<User> GetCurrentUserAsync() =>
        await users.GetByIdAsync(currentUser.Id) ?? throw new UnauthorizedException("User not found.");

    private async Task<GroupInvitation> GetMyInvitationAsync(int invitationId, User user) =>
        await invitations.GetPendingAsync(invitationId, user.Email)
            ?? throw new NotFoundException("Invitation not found.");

    private static InvitationResponse ToResponse(GroupInvitation invitation) => new(
        invitation.Id,
        invitation.GroupId,
        invitation.Group.Name,
        invitation.InvitedByUser.Name,
        invitation.Email);
}
