namespace Wild.Core.Builder;

using Wild.Core.Models;

/// <summary>
/// Generates a tagged pool of position-aware SpecialClues for a given secret.
/// Each clue is labelled with a Category string used by builders to enforce variety.
///
/// Categories: Parity, Range, Comparison, Count, SumParity, Contains
///
/// Range thresholds (2, 4, 5, 6, 8) combined with Parity uniquely identify every
/// digit 0–9, guaranteeing the pool can always reduce to exactly 1 candidate.
/// </summary>
public static class PositionalClueFactory
{
    public record TaggedClue(SpecialClue Clue, string Category);

    // Range thresholds used per position. With Parity these cover all 10 digits.
    //   0,1 → <2 + parity;  2,3 → <4 + parity;  4 → <5 + parity;
    //   5   → <6 + parity;  6,7 → <8 + parity;  8,9 → ≥8 + parity
    private static readonly int[] RangeThresholds = { 2, 4, 5, 6, 8 };

    public static List<TaggedClue> BuildPool(Code secret, int length, Random rng)
    {
        var pool = new List<TaggedClue>();

        // ── Parity: digit N is even / odd ─────────────────────────────────────
        for (int i = 0; i < length; i++)
        {
            int    pos = i;
            string par = secret.Digits[pos] % 2 == 0 ? "even" : "odd";
            pool.Add(new TaggedClue(
                new SpecialClue($"Digit {pos + 1} is {par}.",
                    code => code.Digits[pos] % 2 == secret.Digits[pos] % 2),
                "Parity"));
        }

        // ── Range: multiple thresholds per position ────────────────────────────
        // Generates "digit N < T" or "digit N ≥ T" depending on the secret value.
        // Five thresholds guarantee every digit can be uniquely pinpointed via the pool.
        for (int i = 0; i < length; i++)
        {
            int pos = i;
            foreach (int t in RangeThresholds)
            {
                int threshold = t; // capture for lambda
                if (secret.Digits[pos] < threshold)
                    pool.Add(new TaggedClue(
                        new SpecialClue($"Digit {pos + 1} is no more than {threshold - 1}.",
                            code => code.Digits[pos] < threshold),
                        "Range"));
                else
                    pool.Add(new TaggedClue(
                        new SpecialClue($"Digit {pos + 1} is no less than {threshold}.",
                            code => code.Digits[pos] >= threshold),
                        "Range"));
            }
        }

        // ── Comparison: all distinct pairs (i, j) with i < j ─────────────────
        // Includes adjacent pairs and cross-position pairs (first vs last, etc.)
        for (int a = 0; a < length - 1; a++)
        for (int b = a + 1; b < length; b++)
        {
            int pa = a, pb = b;
            if (secret.Digits[pa] < secret.Digits[pb])
                pool.Add(new TaggedClue(
                    new SpecialClue($"Digit {pa + 1} is less than digit {pb + 1}.",
                        code => code.Digits[pa] < code.Digits[pb]),
                    "Comparison"));
            else if (secret.Digits[pa] > secret.Digits[pb])
                pool.Add(new TaggedClue(
                    new SpecialClue($"Digit {pa + 1} is greater than digit {pb + 1}.",
                        code => code.Digits[pa] > code.Digits[pb]),
                    "Comparison"));
            // equal digits: skip — the clue would apply to all candidates equally
        }

        // ── Count: exact number of odd digits ─────────────────────────────────
        int oddCount = secret.Digits.Count(d => d % 2 != 0);
        pool.Add(new TaggedClue(
            new SpecialClue($"The code has exactly {oddCount} odd digit(s).",
                code => code.Digits.Count(d => d % 2 != 0) == oddCount),
            "Count"));

        // ── SumParity: parity of the digit sum ────────────────────────────────
        int    digitSum = secret.Digits.Sum();
        string sumPar   = digitSum % 2 == 0 ? "even" : "odd";
        pool.Add(new TaggedClue(
            new SpecialClue($"The sum of all digits is {sumPar}.",
                code => code.Digits.Sum() % 2 == digitSum % 2),
            "SumParity"));

        // ── Contains: code includes a specific digit ───────────────────────────
        var distinct    = secret.Digits.Distinct().ToList();
        int targetDigit = distinct[rng.Next(distinct.Count)];
        pool.Add(new TaggedClue(
            new SpecialClue($"The code contains the digit {targetDigit}.",
                code => code.Digits.Contains(targetDigit)),
            "Contains"));

        return pool;
    }
}
