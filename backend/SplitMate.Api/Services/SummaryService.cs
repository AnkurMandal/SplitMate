using SplitMate.Api.Dtos;
using SplitMate.Api.Repositories;

namespace SplitMate.Api.Services;

public class SummaryService(IExpenseRepository expenses, GroupAccess groupAccess)
{
    // Settlements are left out on purpose: paying back a flatmate is not new spending.
    public async Task<MonthlySummaryResponse> GetMonthlyAsync(int groupId, int year, int month)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        var monthExpenses = await expenses.GetForMonthAsync(groupId, year, month);

        var byCategory = monthExpenses
            .GroupBy(e => e.Category)
            .Select(g => new CategoryTotalResponse(g.Key, g.Sum(e => e.Amount)))
            .OrderByDescending(c => c.Amount)
            .ToList();

        var byPerson = group.Members
            .Select(m => new PersonTotalResponse(
                m.UserId,
                m.User.Name,
                Paid: monthExpenses.Where(e => e.PaidByUserId == m.UserId).Sum(e => e.Amount),
                Share: monthExpenses.SelectMany(e => e.Splits).Where(s => s.UserId == m.UserId).Sum(s => s.Amount)))
            .ToList();

        return new MonthlySummaryResponse(year, month, monthExpenses.Sum(e => e.Amount), byCategory, byPerson);
    }
}
