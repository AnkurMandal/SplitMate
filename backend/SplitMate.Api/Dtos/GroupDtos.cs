using System.ComponentModel.DataAnnotations;

namespace SplitMate.Api.Dtos;

public class CreateGroupRequest
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;
}

public record GroupSummaryResponse(int Id, string Name, int MemberCount);

public record GroupDetailsResponse(
    int Id,
    string Name,
    List<MemberResponse> Members,
    List<string> PendingInvitations);

public record MemberResponse(int UserId, string Name, string Email);
