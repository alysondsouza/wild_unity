namespace Wild.Core.Models;

/// <summary>
/// Common interface for all clue types.
/// Every clue must be able to filter a list of candidates.
///
/// Design Pattern: Strategy + Interface Segregation (SOLID — ISP)
/// — RegularClue and SpecialClue are interchangeable here.
/// </summary>
public interface IClue
{
    /// <summary>
    /// Filters the candidate list, keeping only codes consistent with this clue.
    /// </summary>
    /// <param name="candidates">Current list of possible codes.</param>
    /// <returns>Reduced list of candidates that satisfy this clue.</returns>
    List<Code> Filter(List<Code> candidates);

    /// <summary>
    /// Human-readable description of this clue (for CLI display).
    /// </summary>
    string Display();
}
