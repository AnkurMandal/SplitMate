using Microsoft.AspNetCore.Mvc;
using SplitMate.Api.Dtos;
using SplitMate.Api.Services;

namespace SplitMate.Api.Controllers;

[ApiController]
[Route("api")]
public class InvitationsController(InvitationService invitationService) : ControllerBase
{
    /// <summary>Invites a flatmate to the group by email.</summary>
    [HttpPost("groups/{groupId:int}/invitations")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<InvitationResponse>> Invite(int groupId, InviteRequest request)
    {
        var invitation = await invitationService.InviteAsync(groupId, request);
        return StatusCode(StatusCodes.Status201Created, invitation);
    }

    /// <summary>Lists the pending invitations sent to your email.</summary>
    [HttpGet("invitations")]
    public async Task<ActionResult<List<InvitationResponse>>> GetMine() =>
        await invitationService.GetMineAsync();

    /// <summary>Accepts an invitation and joins the group.</summary>
    [HttpPost("invitations/{invitationId:int}/accept")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Accept(int invitationId)
    {
        await invitationService.AcceptAsync(invitationId);
        return NoContent();
    }

    /// <summary>Declines an invitation.</summary>
    [HttpPost("invitations/{invitationId:int}/decline")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Decline(int invitationId)
    {
        await invitationService.DeclineAsync(invitationId);
        return NoContent();
    }
}
