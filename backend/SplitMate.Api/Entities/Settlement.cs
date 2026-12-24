namespace SplitMate.Api.Entities;

// A payment that has been made between two flatmates to clear a debt.
public class Settlement
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime SettledAt { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int FromUserId { get; set; }
    public User FromUser { get; set; } = null!;

    public int ToUserId { get; set; }
    public User ToUser { get; set; } = null!;
}
