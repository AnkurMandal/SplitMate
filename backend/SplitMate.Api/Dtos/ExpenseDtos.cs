using System.ComponentModel.DataAnnotations;
using SplitMate.Api.Entities;

namespace SplitMate.Api.Dtos;

// Value types are nullable with [Required], so a missing field gives a clear error
// instead of silently becoming a default such as 0 or "Rent".
public class CreateExpenseRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required, Range(0.01, 10_000_000)]
    public decimal? Amount { get; init; }

    [Required]
    public int? PaidByUserId { get; init; }

    [Required]
    public DateOnly? Date { get; init; }

    [Required]
    public ExpenseCategory? Category { get; init; }

    [Required]
    public SplitType? SplitType { get; init; }

    /// <summary>The people sharing this expense.</summary>
    [Required, MinLength(1)]
    public List<SplitRequest> Splits { get; init; } = [];
}

public class SplitRequest
{
    [Required]
    public int? UserId { get; init; }

    /// <summary>Needed for a Custom split. Ignored for an Equal split.</summary>
    [Range(0, 10_000_000)]
    public decimal? Amount { get; init; }
}

public record ExpenseResponse(
    int Id,
    string Title,
    decimal Amount,
    int PaidByUserId,
    string PaidByName,
    DateOnly Date,
    ExpenseCategory Category,
    SplitType SplitType,
    List<SplitResponse> Splits);

public record SplitResponse(int UserId, string Name, decimal Amount);
