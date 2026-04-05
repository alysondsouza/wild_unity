using System;
using System.Collections.Generic;
using System.Linq;
using Wild.Core.Builder;
using Wild.Core.Models;
using Wild.Core.Solver;
using Wild.Core.Strategy;

namespace Wild.Game.Services
{
    /// <summary>
    /// Service for Puzzle Mode (Mode 1).
    /// Mirrors PuzzleMode.cs logic without the console loop.
    /// </summary>
    public class PuzzleGameService : IGameService
    {
        private readonly Code        _secret;
        private readonly List<IClue> _clues;

        public PuzzleGameService(int codeLength, Random rng)
        {
            _secret      = Code.Random(codeLength, rng);
            var solver   = new CSPSolver(codeLength);
            var strategy = new RandomClueStrategy(codeLength, rng);
            var toggle   = new SpecialClueToggle(enabled: false, minElimination: 2);
            var pool     = BuildSpecialCluePool(_secret, codeLength);
            var builder  = new MinClueBuilder(strategy, toggle, pool, codeLength, rng);
            _clues       = builder.Build(_secret, solver);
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
                    result.Add(new ClueViewModel
                    {
                        Type = ClueType.Special,
                        Text = clue.Display()
                    });
            }
            return result;
        }

        public SubmitResult SubmitAnswer(int[] digits)
        {
            var guess = new Code(digits);
            return new SubmitResult
            {
                IsCorrect    = guess.Equals(_secret),
                SecretDigits = _secret.Digits
            };
        }

        public ClassicGuessResult? SubmitGuess(int[] digits) => null;

        List<ClueViewModel>? IGameService.GetClues()                => GetClues();
        SubmitResult?        IGameService.SubmitAnswer(int[] digits) => SubmitAnswer(digits);

        private static List<SpecialClue> BuildSpecialCluePool(Code secret, int codeLength)
        {
            var pool = new List<SpecialClue>();

            string parity = secret.Digits[0] % 2 == 0 ? "even" : "odd";
            pool.Add(new SpecialClue(
                $"The first digit is {parity}.",
                code => code.Digits[0] % 2 == secret.Digits[0] % 2));

            int targetDigit = secret.Digits[codeLength / 2];
            pool.Add(new SpecialClue(
                $"The code contains the digit {targetDigit}.",
                code => code.Digits.Contains(targetDigit)));

            if (secret.Digits[0] != secret.Digits[codeLength - 1])
            {
                bool firstGreater = secret.Digits[0] > secret.Digits[codeLength - 1];
                string relation   = firstGreater ? "greater than" : "less than";
                pool.Add(new SpecialClue(
                    $"The first digit is {relation} the last digit.",
                    code => firstGreater
                        ? code.Digits[0] > code.Digits[codeLength - 1]
                        : code.Digits[0] < code.Digits[codeLength - 1]));
            }
            return pool;
        }
    }
}