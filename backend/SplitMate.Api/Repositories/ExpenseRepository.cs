using Microsoft.EntityFrameworkCore;
using SplitMate.Api.Data;
using SplitMate.Api.Entities;

namespace SplitMate.Api.Repositories;

public interface IExpenseRepository
{
    Task<List<Expense>> GetForGroupAsync(int groupId);
    Task<List<Expense>> GetForMonthAsync(int groupId, int year, int month);
    Task AddAsync(Expense expense);
}

public class ExpenseRepository(AppDbContext db) : IExpenseRepository
{
    public Task<List<Expense>> GetForGroupAsync(int groupId) =>
        ExpensesOf(groupId)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .ToListAsync();

    public Task<List<Expense>> GetForMonthAsync(int groupId, int year, int month)
    {
        // A date range (instead of e.Date.Month == month) lets SQL Server use the GroupId + Date index.
        var firstDay = new DateOnly(year, month, 1);
        var lastDay = new DateOnly(year, month, DateTime.DaysInMonth(year, month));

        return ExpensesOf(groupId)
            .Where(e => e.Date >= firstDay && e.Date <= lastDay)
            .ToListAsync();
    }

    public async Task AddAsync(Expense expense)
    {
        db.Expenses.Add(expense);
        await db.SaveChangesAsync();
    }

    private IQueryable<Expense> ExpensesOf(int groupId) =>
        db.Expenses
            .AsNoTracking()
            .Include(e => e.Splits)
            .Where(e => e.GroupId == groupId);
}
