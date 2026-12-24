using System.Numerics;

namespace SplitMate.Api.Services;

public record Payment(int FromUserId, int ToUserId, decimal Amount);

// Finds the fewest payments that bring every balance to zero.
//
// A group of 5 people can always be settled with 4 payments, because each payment settles at least one
// person and the last one settles two. But if those 5 people are really a 3 and a 2 that each add up to
// zero on their own, they need only 2 + 1 = 3 payments. So: more separate groups means fewer payments.
public static class DebtSimplifier
{
    // The search below tries every combination, so its work doubles with each person.
    private const int MaxPeopleForFullSearch = 15;

    public static List<Payment> Simplify(Dictionary<int, decimal> balances)
    {
        var people = balances.Where(b => b.Value != 0).ToList();

        // Very large groups skip the search. They still need at most (people - 1) payments.
        var groups = people.Count <= MaxPeopleForFullSearch ? SplitIntoZeroGroups(people) : [people];

        return groups.SelectMany(SettleGroup).ToList();
    }

    // The person who owes the most pays the person who should get the most, until everyone is at zero.
    private static List<Payment> SettleGroup(List<KeyValuePair<int, decimal>> group)
    {
        var balances = group.ToDictionary(p => p.Key, p => p.Value);
        var payments = new List<Payment>();

        while (true)
        {
            var debtor = balances.MinBy(b => b.Value);
            var creditor = balances.MaxBy(b => b.Value);
            if (debtor.Value >= 0 || creditor.Value <= 0)
                return payments;

            var amount = Math.Min(-debtor.Value, creditor.Value);
            balances[debtor.Key] += amount;
            balances[creditor.Key] -= amount;
            payments.Add(new Payment(debtor.Key, creditor.Key, amount));
        }
    }

    // Splits people into as many groups as possible, where each group adds up to zero.
    // A set of people is stored as the bits of a number: 0101 means person 0 and person 2.
    private static List<List<KeyValuePair<int, decimal>>> SplitIntoZeroGroups(List<KeyValuePair<int, decimal>> people)
    {
        var everyone = (1 << people.Count) - 1;
        var total = new decimal[everyone + 1];     // Sum of the balances in each set.
        var groupCount = new int[everyone + 1];    // Most zero groups that fit in each set.
        var lastPerson = new int[everyone + 1];    // Who to take out of the set to get that best result.

        // Go from small sets to large ones, so the answer without one person is always known already.
        for (var set = 1; set <= everyone; set++)
        {
            var firstPerson = BitOperations.TrailingZeroCount(set);
            total[set] = total[set & ~(1 << firstPerson)] + people[firstPerson].Value;

            var best = -1;
            for (var i = 0; i < people.Count; i++)
            {
                var without = set & ~(1 << i);
                if (without != set && groupCount[without] > best)
                {
                    best = groupCount[without];
                    lastPerson[set] = i;
                }
            }

            groupCount[set] = total[set] == 0 ? best + 1 : best;
        }

        // Walk back from everyone to nobody. Each time the rest adds up to zero, one group is complete.
        var groups = new List<List<KeyValuePair<int, decimal>>>();
        var current = new List<KeyValuePair<int, decimal>>();
        for (var set = everyone; set != 0;)
        {
            var person = lastPerson[set];
            current.Add(people[person]);
            set &= ~(1 << person);

            if (total[set] == 0)
            {
                groups.Add(current);
                current = [];
            }
        }

        return groups;
    }
}
