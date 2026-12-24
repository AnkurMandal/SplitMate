using SplitMate.Api.Entities;

namespace SplitMate.Api.Services;

public static class BalanceCalculator
{
    // One number per person. Plus: the group owes them. Minus: they owe the group.
    // All balances together always add up to zero.
    public static Dictionary<int, decimal> Calculate(
        IEnumerable<int> memberIds,
        IEnumerable<Expense> expenses,
        IEnumerable<Settlement> settlements)
    {
        var balances = memberIds.ToDictionary(id => id, _ => 0m);

        foreach (var expense in expenses)
        {
            balances[expense.PaidByUserId] += expense.Amount;

            foreach (var split in expense.Splits)
                balances[split.UserId] -= split.Amount;
        }

        // Paying a flatmate back lowers what the payer owes and what the receiver should still get.
        foreach (var settlement in settlements)
        {
            balances[settlement.FromUserId] += settlement.Amount;
            balances[settlement.ToUserId] -= settlement.Amount;
        }

        return balances;
    }
}
