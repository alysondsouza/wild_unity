namespace Wild.Core.Models;

/// <summary>
/// Holds the result of comparing a guess to the secret code.
/// ✅ Correct   — right digit, right position
/// 🔄 Misplaced — right digit, wrong position
/// ❌ Wrong     — digit not in the code
/// </summary>
public class Feedback
{
    public int Correct { get; }    // ✅
    public int Misplaced { get; }  // 🔄
    public int Wrong { get; }      // ❌

    public Feedback(int correct, int misplaced, int wrong)
    {
        if (correct < 0 || misplaced < 0 || wrong < 0)
            throw new ArgumentException("Feedback counts cannot be negative.");

        Correct = correct;
        Misplaced = misplaced;
        Wrong = wrong;
    }

    /// <summary>
    /// A unique string key for this feedback pattern — used for diversity checks.
    /// e.g. "1-2-0"
    /// </summary>
    public string PatternKey => $"{Correct}-{Misplaced}-{Wrong}";

    // Human-readable display e.g. "✅ 1  🔄 2  ❌ 0"
    public override string ToString() => $"✅ {Correct}  🔄 {Misplaced}  ❌ {Wrong}";

    // Value equality — same pattern = same feedback
    public override bool Equals(object? obj)
    {
        if (obj is not Feedback other) return false;
        return Correct == other.Correct &&
               Misplaced == other.Misplaced &&
               Wrong == other.Wrong;
    }

    public override int GetHashCode() => PatternKey.GetHashCode();
}
