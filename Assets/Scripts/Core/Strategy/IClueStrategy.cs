namespace Wild.Core.Strategy;

using Wild.Core.Models;

/// <summary>
/// Interface for clue generation strategies.
/// Defines how the next guess is picked from the remaining candidates.
///
/// Design Pattern: Strategy (SOLID — OCP)
/// — swap RandomClueStrategy for MinimaxClueStrategy without touching MinClueBuilder.
/// </summary>
public interface IClueStrategy
{
    /// <summary>
    /// Picks the next guess to use as a clue.
    /// </summary>
    /// <param name="candidates">Remaining valid candidates.</param>
    /// <param name="secret">The secret code — used to generate feedback.</param>
    /// <param name="usedPatterns">Feedback patterns already used — enforces diversity.</param>
    /// <returns>A RegularClue ready to be applied, or null if no valid clue found.</returns>
    RegularClue? PickClue(List<Code> candidates, Code secret, HashSet<string> usedPatterns, HashSet<Code> usedGuesses);
}
