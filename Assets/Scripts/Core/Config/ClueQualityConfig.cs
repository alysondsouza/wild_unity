namespace Wild.Core.Config;

using Wild.Core.Models;

/// <summary>
/// Defines the quality rules for clues based on code length.
///
/// Rule philosophy (derived from real puzzle examples):
///   ✅ Accept: 0-1-x, 0-2-x, 1-0-x, 1-1-x  — useful, not too revealing
///   ✅ Accept: 0-0-codeLength                 — all wrong = eliminates all digits
///   ❌ Reject: 0-0-x (partial)               — wrong-only gives no structure
///   ❌ Reject: correct + misplaced >= length  — all digits accounted for, too revealing
///   ❌ Reject: correct > MaxCorrect           — too many exact positions revealed
///   ❌ Reject: misplaced > MaxMisplaced       — too many digits revealed
///   ❌ Reject: correct == codeLength          — that IS the answer
/// </summary>
public class ClueQualityConfig
{
    public int MaxCorrect { get; }
    public int MaxMisplaced { get; }
    public int MinWrong { get; }

    public ClueQualityConfig(int maxCorrect, int maxMisplaced, int minWrong)
    {
        MaxCorrect   = maxCorrect;
        MaxMisplaced = maxMisplaced;
        MinWrong     = minWrong;
    }

    /// <summary>
    /// Returns true if this feedback pattern is acceptable as a puzzle clue.
    /// </summary>
    public bool IsAcceptable(Feedback feedback, int codeLength)
    {
        // ❌ Never give away the answer
        if (feedback.Correct == codeLength) return false;

        // ✅ All-wrong is accepted only if it covers the full code length
        // e.g. 0-0-3 on a 3-digit code eliminates all 3 digits — very useful
        // e.g. 0-0-2 on a 3-digit code is useless — only tells us 2 random digits are wrong
        if (feedback.Correct == 0 && feedback.Misplaced == 0)
            return feedback.Wrong == codeLength;

        // ❌ All digits accounted for = too revealing
        // e.g. 0-3-0, 1-2-0, 2-1-0 — player knows exactly which digits are in the code
        if (feedback.Correct + feedback.Misplaced >= codeLength) return false;

        // ❌ Too many exact positions revealed
        if (feedback.Correct > MaxCorrect) return false;

        // ❌ Too many misplaced digits revealed
        if (feedback.Misplaced > MaxMisplaced) return false;

        return true;
    }

    /// <summary>
    /// Returns the default config for a given code length.
    /// MaxCorrect=1, MaxMisplaced=2 across all lengths — consistent philosophy.
    /// </summary>
    public static ClueQualityConfig ForLength(int codeLength)
    {
        return codeLength switch
        {
            3 => new ClueQualityConfig(maxCorrect: 1, maxMisplaced: 2, minWrong: 0),
            4 => new ClueQualityConfig(maxCorrect: 1, maxMisplaced: 2, minWrong: 0),
            5 => new ClueQualityConfig(maxCorrect: 2, maxMisplaced: 2, minWrong: 0),
            6 => new ClueQualityConfig(maxCorrect: 2, maxMisplaced: 2, minWrong: 0),
            7 => new ClueQualityConfig(maxCorrect: 2, maxMisplaced: 2, minWrong: 0),
            _ => throw new ArgumentOutOfRangeException(nameof(codeLength), "Code length must be between 3 and 7.")
        };
    }
}
