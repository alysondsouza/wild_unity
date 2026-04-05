using System;
using System.Collections.Generic;
using Wild.Core.Builder;
using Wild.Core.Models;
using Wild.Core.Solver;

namespace Wild.Game.Services
{
    /// <summary>
    /// Service for Puzzle Mode Positional (Mode 2).
    /// All clues are logical/positional SpecialClues.
    /// Mirrors PuzzleModePositional.cs without the console loop.
    /// </summary>
    public class PuzzlePositionalGameService : IGameService
    {
        private readonly Code              _secret;
        private readonly List<SpecialClue> _clues;

        public PuzzlePositionalGameService(int codeLength, Random rng)
        {
            _secret     = Code.Random(codeLength, rng);
            var solver  = new CSPSolver(codeLength);
            var pool    = PositionalClueFactory.BuildPool(_secret, codeLength, rng);
            var builder = new PositionalClueBuilder(codeLength, rng);
            _clues      = builder.Build(pool, solver);
        }

        public List<ClueViewModel> GetClues()
        {
            var result = new List<ClueViewModel>();
            foreach (var clue in _clues)
                result.Add(new ClueViewModel { Type = ClueType.Special, Text = clue.Display() });
            return result;
        }

        public SubmitResult SubmitAnswer(int[] digits) => new SubmitResult
        {
            IsCorrect    = new Code(digits).Equals(_secret),
            SecretDigits = _secret.Digits
        };

        public ClassicGuessResult? SubmitGuess(int[] digits) => null;

        List<ClueViewModel>? IGameService.GetClues()                => GetClues();
        SubmitResult?        IGameService.SubmitAnswer(int[] digits) => SubmitAnswer(digits);
    }
}