namespace Wild.Core.Strategy;

using Wild.Core.Models;

/// <summary>
/// Constructs a guess directly from the secret code given a desired feedback pattern.
/// No full-space scanning — O(codeLength) per guess.
///
/// Algorithm:
///   1. Place CORRECT digits  — pick positions, put secret[i] at i
///   2. Place MISPLACED digits — pick remaining positions, put secret[i] at j ≠ i
///   3. Fill rest             — digits not present in secret (random)
///
/// Returns null if the pattern cannot be satisfied (e.g. not enough non-secret digits).
/// </summary>
public static class PatternBasedClueBuilder
{
    private const int MaxAttempts = 50; // retry if misplaced placement collides

    /// <summary>
    /// Builds a guess that will produce the given (correct, misplaced) feedback
    /// when evaluated against the secret.
    /// </summary>
    public static Code? BuildGuess(
        Code secret,
        int correct,
        int misplaced,
        System.Random rng)
    {
        int length = secret.Length;
        int wrong  = length - correct - misplaced;

        // Sanity check
        if (correct < 0 || misplaced < 0 || wrong < 0) return null;
        if (correct == length) return null; // that IS the answer

        // Digits not in secret — used to fill "wrong" positions
        var secretDigits   = new HashSet<int>(secret.Digits);
        var nonSecretDigits = Enumerable.Range(0, 10)
            .Where(d => !secretDigits.Contains(d))
            .ToList();

        // Need enough non-secret digits to fill wrong positions
        if (nonSecretDigits.Count == 0 && wrong > 0) return null;

        for (int attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var guess     = new int[length];
            var usedPos   = new HashSet<int>(); // positions already assigned
            bool failed   = false;

            // --- Step 1: place CORRECT digits ---
            var correctPositions = PickDistinct(Enumerable.Range(0, length).ToList(), correct, rng);
            foreach (int pos in correctPositions)
            {
                guess[pos] = secret.Digits[pos];
                usedPos.Add(pos);
            }

            // --- Step 2: place MISPLACED digits ---
            // Pick secret positions whose digits will be misplaced
            var remainingSecretPositions = Enumerable.Range(0, length)
                .Where(p => !correctPositions.Contains(p))
                .ToList();

            var misplacedSources = PickDistinct(remainingSecretPositions, misplaced, rng);

            // Free positions not yet assigned, shuffled for randomness
            var freePositions = Enumerable.Range(0, length)
                .Where(p => !usedPos.Contains(p))
                .OrderBy(_ => rng.Next())
                .ToList();

            // Iterate by source so each source claims exactly one free position != its own index.
            // This avoids the overwrite bug that occurred when a swap target was later re-iterated.
            foreach (int sourcePos in misplacedSources)
            {
                int digitToPlace = secret.Digits[sourcePos];

                // First free position that is NOT the source index (placing there would be correct, not misplaced)
                int targetIdx = freePositions.FindIndex(p => p != sourcePos);
                if (targetIdx == -1) { failed = true; break; }

                int targetPos = freePositions[targetIdx];
                guess[targetPos] = digitToPlace;
                usedPos.Add(targetPos);
                freePositions.RemoveAt(targetIdx);
            }

            if (failed) continue;

            // --- Step 3: fill remaining positions with non-secret digits ---
            var remaining = Enumerable.Range(0, length).Where(p => !usedPos.Contains(p)).ToList();
            foreach (int pos in remaining)
            {
                if (nonSecretDigits.Count == 0) { failed = true; break; }
                // Pick random non-secret digit (allow repeats among wrong positions)
                guess[pos] = nonSecretDigits[rng.Next(nonSecretDigits.Count)];
                usedPos.Add(pos);
            }

            if (failed) continue;

            // --- Verify the guess produces exactly the expected feedback ---
            var built    = new Code(guess);
            var feedback = ClueEvaluator.Evaluate(built, secret);

            if (feedback.Correct == correct && feedback.Misplaced == misplaced)
                return built;

            // Mismatch — retry (can happen with repeated digits in secret)
        }

        return null; // could not satisfy pattern after MaxAttempts
    }

    /// <summary>
    /// Picks `count` distinct elements randomly from a list.
    /// </summary>
    private static List<T> PickDistinct<T>(List<T> source, int count, System.Random rng)
    {
        if (count == 0) return new List<T>();
        var copy = source.ToList();
        var result = new List<T>();
        for (int i = 0; i < count && copy.Count > 0; i++)
        {
            int idx = rng.Next(copy.Count);
            result.Add(copy[idx]);
            copy.RemoveAt(idx);
        }
        return result;
    }
}
