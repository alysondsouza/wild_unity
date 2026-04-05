using System;

namespace Wild.Game.Services
{
    /// <summary>
    /// DTO — result of submitting an answer in Puzzle Mode.
    /// Returned by IGameService.SubmitAnswer().
    /// </summary>
    public class SubmitResult
    {
        public bool  IsCorrect    { get; set; }
        public int[] SecretDigits { get; set; } = Array.Empty<int>();
    }
}