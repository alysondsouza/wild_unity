using System;
using System.Collections.Generic;
using Wild.Core.Builder;
using Wild.Core.Models;
using Wild.Core.Solver;
using Wild.Core.Strategy;

namespace Wild.Game.Services
{
    /// <summary>
    /// Service for Puzzle Mode Hybrid (Mode 3).
    /// Mixes positional SpecialClues with regular RegularClues.
    /// Mirrors PuzzleModeHybrid.cs without the console loop.
    /// </summary>
    public class PuzzleHybridGameService : IGameService
    {
        private readonly Code        _secret;
        private readonly List<IClue> _clues;

        public PuzzleHybridGameService(int codeLength, Random rng, int maxPositionalClues = 2)
        {
            _secret      = Code.Random(codeLength, rng);
            var solver   = new CSPSolver(codeLength);
            var pool     = PositionalClueFactory.BuildPool(_secret, codeLength, rng);
            var strategy = new RandomClueStrategy(codeLength, rng);
            var builder  = new HybridClueBuilder(strategy, maxPositionalClues, codeLength, rng);
            _clues       = builder.Build(_secret, solver, pool);
        }

        public List<ClueViewModel> GetClues()
        {
            var result = new List<ClueViewModel>();
            foreach (var clue in _clues)
            {
                if (clue is RegularClue r)
                    result.Add(new ClueViewModel
                    {
                        Type        = ClueType.Regular,
                        GuessDigits = r.Guess.Digits,
                        Correct     = r.Feedback.Correct,
                        Misplaced   = r.Feedback.Misplaced,
                        Wrong       = r.Feedback.Wrong
                    });
                else
                    result.Add(new ClueViewModel { Type = ClueType.Special, Text = clue.Display() });
            }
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