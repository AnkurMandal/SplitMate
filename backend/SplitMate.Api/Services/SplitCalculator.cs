namespace SplitMate.Api.Services;

public static class SplitCalculator
{
    // 100 split by 3 is 33.33 each, which leaves 0.01 over. The leftover paise are given out
    // one at a time to the first people, so the shares always add up to the exact amount.
    public static List<decimal> SplitEqually(decimal amount, int people)
    {
        var share = Math.Floor(amount * 100 / people) / 100;
        var leftoverPaise = (int)((amount - share * people) * 100);

        return Enumerable.Range(0, people)
            .Select(i => i < leftoverPaise ? share + 0.01m : share)
            .ToList();
    }
}
