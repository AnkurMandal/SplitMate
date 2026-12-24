namespace SplitMate.Api.Entities;

// One person's share of one expense. All shares of an expense add up to Expense.Amount.
public class ExpenseSplit
{
    public int ExpenseId { get; set; }
    public Expense Expense { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public decimal Amount { get; set; }
}
