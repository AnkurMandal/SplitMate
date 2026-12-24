using System.ComponentModel.DataAnnotations;

namespace SplitMate.Api.Dtos;

public class CreateSettlementRequest
{
    /// <summary>The person who paid.</summary>
    [Required]
    public int? FromUserId { get; init; }

    /// <summary>The person who received the money.</summary>
    [Required]
    public int? ToUserId { get; init; }

    [Required, Range(0.01, 10_000_000)]
    public decimal? Amount { get; init; }
}

public record SettlementResponse(
    int Id,
    int FromUserId,
    string FromName,
    int ToUserId,
    string ToName,
    decimal Amount,
    DateTime SettledAt);
