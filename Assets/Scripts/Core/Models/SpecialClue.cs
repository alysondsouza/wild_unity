namespace Wild.Core.Models;

/// <summary>
/// A special clue: a human-readable logical condition with a predicate filter.
/// Examples: "Position 2 is even", "No digit is zero", "Digit 1 > Digit 3"
///
/// Design Pattern: Strategy (implements IClue)
/// The condition is injected as a Func — no subclassing needed per type.
/// </summary>
public class SpecialClue : IClue
{
    // Human-readable label shown to the player
    private readonly string _description;

    // The actual filter logic — returns true if a candidate satisfies the condition
    private readonly Func<Code, bool> _condition;

    /// <param name="description">Text shown to the player, e.g. "Position 2 is even"</param>
    /// <param name="condition">Predicate — returns true if the candidate satisfies the clue</param>
    public SpecialClue(string description, Func<Code, bool> condition)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty.", nameof(description));

        _description = description;
        _condition = condition ?? throw new ArgumentNullException(nameof(condition));
    }

    /// <summary>
    /// Filters candidates by applying the injected predicate.
    /// </summary>
    public List<Code> Filter(List<Code> candidates)
    {
        return candidates.Where(_condition).ToList();
    }

    public string Display() => _description;
}
