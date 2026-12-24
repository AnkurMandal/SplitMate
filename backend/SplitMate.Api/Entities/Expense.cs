namespace SplitMate.Api.Entities;

public class Expense
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public ExpenseCategory Category { get; set; }
    public SplitType SplitType { get; set; }
    public DateTime CreatedAt { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int PaidByUserId { get; set; }
    public User PaidByUser { get; set; } = null!;

    public ICollection<ExpenseSplit> Splits { get; set; } = new List<ExpenseSplit>();
}
