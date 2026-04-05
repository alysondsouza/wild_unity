using System;

namespace Wild.Game.Services
{
    /// <summary>
    /// DTO — result of submitting a guess in Classic Mode.
    /// Returned by IGameService.SubmitGuess().
    /// </summary>
    public class ClassicGuessResult
    {
        public int  Correct         { get; set; }
        public int  Misplaced       { get; set; }
        public int  Wrong           { get; set; }
        public bool IsWon           { get; set; }
        public bool IsOutOfGuesses  { get; set; }
        public int[] SecretDigits   { get; set; } = Array.Empty<int>();
        public int  GuessesUsed     { get; set; }
        public int  MaxGuesses      { get; set; }
    }
}