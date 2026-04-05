using System;
using System.Collections.Generic;
using Wild.Core.Models;

namespace Wild.Game.Services
{
    /// <summary>
    /// Service for Classic Mode (Mode 4).
    /// Accepts guesses one at a time, returns feedback + game state.
    /// Mirrors ClassicMode.cs without the console loop.
    /// </summary>
    public class ClassicGameService : IGameService
    {
        private readonly Code _secret;
        private readonly int  _maxGuesses;
        private readonly int  _codeLength;
        private int           _guessesUsed;

        public ClassicGameService(int codeLength, Random rng, int maxGuesses = 10)
        {
            _codeLength  = codeLength;
            _maxGuesses  = maxGuesses;
            _secret      = Code.Random(codeLength, rng);
            _guessesUsed = 0;
        }

        public ClassicGuessResult SubmitGuess(int[] digits)
        {
            _guessesUsed++;
            var guess    = new Code(digits);
            var feedback = ClueEvaluator.Evaluate(guess, _secret);
            bool isWon          = feedback.Correct == _codeLength;
            bool isOutOfGuesses = !isWon && _guessesUsed >= _maxGuesses;

            return new ClassicGuessResult
            {
                Correct        = feedback.Correct,
                Misplaced      = feedback.Misplaced,
                Wrong          = feedback.Wrong,
                IsWon          = isWon,
                IsOutOfGuesses = isOutOfGuesses,
                SecretDigits   = (isWon || isOutOfGuesses) ? _secret.Digits : Array.Empty<int>(),
                GuessesUsed    = _guessesUsed,
                MaxGuesses     = _maxGuesses
            };
        }

        public List<ClueViewModel>? GetClues()               => null;
        public SubmitResult?        SubmitAnswer(int[] digits) => null;
        ClassicGuessResult? IGameService.SubmitGuess(int[] digits) => SubmitGuess(digits);
    }
}