namespace SplitMate.Api.Entities;

// Stores an email instead of a UserId, because the invited person may not have an account yet.
public class GroupInvitation
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public InvitationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int InvitedByUserId { get; set; }
    public User InvitedByUser { get; set; } = null!;
}
