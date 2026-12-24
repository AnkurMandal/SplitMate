using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Tests.Fakes;

namespace SplitMate.Tests.Services;

public class InvitationServiceTests
{
    private readonly TestFlat _flat = new();

    [Fact]
    public async Task Accept_InvitedPerson_JoinsTheGroup()
    {
        var invitation = await Invite("Zoya@Example.com"); // Upper case must not matter.
        _flat.CurrentUser.Id = TestFlat.Zoya;

        await _flat.InvitationService.AcceptAsync(invitation.Id);

        Assert.Contains(_flat.Groups.Items[0].Members, m => m.UserId == TestFlat.Zoya);
        Assert.Equal(InvitationStatus.Accepted, _flat.Invitations.Items[0].Status);
    }

    [Fact]
    public async Task Accept_SomeoneElsesInvitation_IsRefused()
    {
        var invitation = await Invite("new.flatmate@example.com");
        _flat.CurrentUser.Id = TestFlat.Zoya;

        await Assert.ThrowsAsync<NotFoundException>(() => _flat.InvitationService.AcceptAsync(invitation.Id));
        Assert.DoesNotContain(_flat.Groups.Items[0].Members, m => m.UserId == TestFlat.Zoya);
    }

    [Fact]
    public async Task Invite_ExistingMember_IsRefused()
    {
        await Assert.ThrowsAsync<ConflictException>(() => Invite("RAVI@example.com"));
    }

    [Fact]
    public async Task Invite_AlreadyInvited_IsRefused()
    {
        await Invite("zoya@example.com");

        await Assert.ThrowsAsync<ConflictException>(() => Invite("zoya@example.com"));
    }

    [Fact]
    public async Task Invite_AfterDeclining_IsAllowedAgain()
    {
        var invitation = await Invite("zoya@example.com");
        _flat.CurrentUser.Id = TestFlat.Zoya;
        await _flat.InvitationService.DeclineAsync(invitation.Id);

        _flat.CurrentUser.Id = TestFlat.Asha;
        await Invite("zoya@example.com");

        Assert.Equal(2, _flat.Invitations.Items.Count);
    }

    private Task<InvitationResponse> Invite(string email) =>
        _flat.InvitationService.InviteAsync(TestFlat.GroupId, new InviteRequest { Email = email });
}
