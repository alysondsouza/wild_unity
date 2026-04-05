using System.Collections.Generic;

namespace Wild.Game.Services
{
    /// <summary>
    /// Common interface for all game mode services.
    /// Replaces IGameMode.Run() — each method is called by a Presenter on a UI event.
    /// Design Pattern: Strategy (SOLID OCP, DIP).
    /// </summary>
    public interface IGameService
    {
        /// <summary>Builds clues for Puzzle Mode. Null for Classic.</summary>
        List<ClueViewModel>?  GetClues();

        /// <summary>Checks player answer in Puzzle Mode. Null for Classic.</summary>
        SubmitResult?         SubmitAnswer(int[] digits);

        /// <summary>Evaluates one guess in Classic Mode. Null for Puzzle.</summary>
        ClassicGuessResult?   SubmitGuess(int[] digits);
    }
}