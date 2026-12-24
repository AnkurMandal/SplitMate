using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Api.Repositories;

namespace SplitMate.Api.Services;

public class ExpenseService(IExpenseRepository expenses, GroupAccess groupAccess)
{
    public async Task<List<ExpenseResponse>> GetForGroupAsync(int groupId)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        var groupExpenses = await expenses.GetForGroupAsync(groupId);
        return groupExpenses.Select(e => ToResponse(e, group)).ToList();
    }

    public async Task<ExpenseResponse> CreateAsync(int groupId, CreateExpenseRequest request)
    {
        var group = await groupAccess.GetMyGroupAsync(groupId);
        Validate(request, group);

        var expense = new Expense
        {
            GroupId = groupId,
            Title = request.Title.Trim(),
            Amount = request.Amount!.Value,
            PaidByUserId = request.PaidByUserId!.Value,
            Date = request.Date!.Value,
            Category = request.Category!.Value,
            SplitType = request.SplitType!.Value,
            CreatedAt = DateTime.UtcNow,
            Splits = BuildSplits(request)
        };

        await expenses.AddAsync(expense);
        return ToResponse(expense, group);
    }

    // Simple field checks are attributes on the DTO. These rules need the group or several fields together.
    private static void Validate(CreateExpenseRequest request, Group group)
    {
        if (request.Splits.Any(s => s is null))
            throw new BadRequestException("The split list cannot contain empty entries.");

        var memberIds = group.Members.Select(m => m.UserId).ToHashSet();
        var splitUserIds = request.Splits.Select(s => s.UserId!.Value).ToList();

        if (!memberIds.Contains(request.PaidByUserId!.Value))
            throw new BadRequestException("The person who paid must be a member of the group.");

        if (splitUserIds.Any(id => !memberIds.Contains(id)))
            throw new BadRequestException("Everyone in the split must be a member of the group.");

        if (splitUserIds.Distinct().Count() != splitUserIds.Count)
            throw new BadRequestException("Each person can appear only once in the split.");

        Money.EnsureTwoDecimals(request.Amount!.Value);

        if (request.SplitType == SplitType.Custom)
        {
            if (request.Splits.Any(s => s.Amount is null))
                throw new BadRequestException("A custom split needs an amount for each person.");

            foreach (var split in request.Splits)
                Money.EnsureTwoDecimals(split.Amount!.Value);

            var total = request.Splits.Sum(s => s.Amount!.Value);
            if (total != request.Amount)
                throw new BadRequestException($"The split adds up to {total:0.00}, but the expense is {request.Amount:0.00}.");
        }
    }

    private static List<ExpenseSplit> BuildSplits(CreateExpenseRequest request)
    {
        var amounts = request.SplitType == SplitType.Equal
            ? SplitCalculator.SplitEqually(request.Amount!.Value, request.Splits.Count)
            : request.Splits.Select(s => s.Amount!.Value).ToList();

        return request.Splits
            .Select((s, i) => new ExpenseSplit { UserId = s.UserId!.Value, Amount = amounts[i] })
            .ToList();
    }

    private static ExpenseResponse ToResponse(Expense expense, Group group)
    {
        var names = group.Members.ToDictionary(m => m.UserId, m => m.User.Name);

        return new ExpenseResponse(
            expense.Id,
            expense.Title,
            expense.Amount,
            expense.PaidByUserId,
            names[expense.PaidByUserId],
            expense.Date,
            expense.Category,
            expense.SplitType,
            expense.Splits.Select(s => new SplitResponse(s.UserId, names[s.UserId], s.Amount)).ToList());
    }
}
