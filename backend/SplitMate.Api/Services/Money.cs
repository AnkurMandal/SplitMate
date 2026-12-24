using SplitMate.Api.Exceptions;

namespace SplitMate.Api.Services;

public static class Money
{
    // The database keeps 2 decimals. Without this check it would silently round 10.005.
    public static void EnsureTwoDecimals(decimal amount)
    {
        if (amount != decimal.Round(amount, 2))
            throw new BadRequestException("Amounts can have at most 2 decimal places.");
    }
}
