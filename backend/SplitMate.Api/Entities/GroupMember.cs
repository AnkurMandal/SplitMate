namespace SplitMate.Api.Entities;

// Join table: one user can be in many groups, one group has many users.
public class GroupMember
{
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime JoinedAt { get; set; }
}
