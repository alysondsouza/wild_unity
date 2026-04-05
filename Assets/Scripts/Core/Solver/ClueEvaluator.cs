namespace Wild.Core.Models;

/// <summary>
/// Compares a guess to the secret code and produces ✅🔄❌ feedback.
///
/// Rules:
///   ✅ Correct   — right digit, right position
///   🔄 Misplaced — right digit, wrong position (not already counted as ✅)
///   ❌ Wrong     — digit not present anywhere in the secret
///
/// Design: Static utility class — no state, pure function.
/// Single Responsibility (SOLID — SRP): only does evaluation, nothing else.
/// </summary>
public static class ClueEvaluator
{
    /// <summary>
    /// Evaluates a guess against a secret code.
    /// Both must have the same length.
    /// </summary>
    public static Feedback Evaluate(Code guess, Code secret)
    {
        if (guess.Length != secret.Length)
            throw new ArgumentException("Guess and secret must have the same length.");

        int length = guess.Length;
        int correct = 0;
        int misplaced = 0;

        // Track which positions are already accounted for
        bool[] secretMatched = new bool[length];
        bool[] guessMatched = new bool[length];

        // --- Pass 1: find ✅ correct (right digit, right position) ---
        for (int i = 0; i < length; i++)
        {
            if (guess.Digits[i] == secret.Digits[i])
            {
                correct++;
                secretMatched[i] = true;
                guessMatched[i] = true;
            }
        }

        // --- Pass 2: find 🔄 misplaced (right digit, wrong position) ---
        for (int i = 0; i < length; i++)
        {
            if (guessMatched[i]) continue; // already counted as ✅

            for (int j = 0; j < length; j++)
            {
                if (secretMatched[j]) continue; // secret digit already used

                if (guess.Digits[i] == secret.Digits[j])
                {
                    misplaced++;
                    secretMatched[j] = true; // prevent double-counting
                    break;
                }
            }
        }

        // ❌ wrong = everything not accounted for
        int wrong = length - correct - misplaced;

        return new Feedback(correct, misplaced, wrong);
    }
}
