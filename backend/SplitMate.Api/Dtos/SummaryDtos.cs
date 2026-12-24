using SplitMate.Api.Entities;

namespace SplitMate.Api.Dtos;

public record MonthlySummaryResponse(
    int Year,
    int Month,
    decimal TotalSpent,
    List<CategoryTotalResponse> ByCategory,
    List<PersonTotalResponse> ByPerson);

public record CategoryTotalResponse(ExpenseCategory Category, decimal Amount);

// Paid = money this person handed over. Share = what their part of the expenses cost.
public record PersonTotalResponse(int UserId, string Name, decimal Paid, decimal Share);
