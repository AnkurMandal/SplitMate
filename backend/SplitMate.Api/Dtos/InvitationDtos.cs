using System.ComponentModel.DataAnnotations;

namespace SplitMate.Api.Dtos;

public class InviteRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;
}

public record InvitationResponse(int Id, int GroupId, string GroupName, string InvitedBy, string Email);
