namespace Wild.Core.Models;

/// <summary>
/// A standard clue: a guess paired with its ✅🔄❌ feedback.
/// Filters candidates by checking which codes would produce the same feedback
/// if the guess were applied to them.
///
/// Design Pattern: Strategy (implements IClue)
/// </summary>
public class RegularClue : IClue
{
    public Code Guess { get; }
    public Feedback Feedback { get; }

    // Used externally for diversity checks (unique pattern per puzzle)
    public string PatternKey => Feedback.PatternKey;

    public RegularClue(Code guess, Feedback feedback)
    {
        Guess = guess ?? throw new ArgumentNullException(nameof(guess));
        Feedback = feedback ?? throw new ArgumentNullException(nameof(feedback));
    }

    /// <summary>
    /// Keeps only candidates that would produce the same feedback as this clue.
    /// </summary>
    public List<Code> Filter(List<Code> candidates)
        => FilterWith(candidates, ClueEvaluator.Evaluate);

    /// <summary>
    /// Preferred method — filters using an injected evaluation function.
    /// evaluateFn: takes a candidate and returns the feedback if Guess were checked against it.
    /// </summary>
    public List<Code> FilterWith(List<Code> candidates, Func<Code, Code, Feedback> evaluateFn)
    {
        return candidates
            .Where(candidate => evaluateFn(Guess, candidate).Equals(Feedback))
            .ToList();
    }

    // e.g. "Guess: 3 7 1  →  ✅ 1  🔄 0  ❌ 2"
    public string Display() => $"Guess: {Guess}  →  {Feedback}";
}
