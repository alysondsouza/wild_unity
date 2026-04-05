namespace Wild.Core.Modes;

using Wild.Core.Models;
using Wild.Core.Solver;

/// <summary>
/// Mode B — Classic Mode.
/// The system generates a secret. The player guesses each round.
/// After each guess the system returns ✅🔄❌ feedback.
/// The player wins when their guess matches the secret exactly.
///
/// Implements IGameMode — loop is fully self-contained here.
/// </summary>
public class ClassicMode : IGameMode
{
    private readonly int _codeLength;
    private readonly System.Random _rng;
    private readonly int _maxGuesses;

    /// <param name="codeLength">Length of the secret code (3–7).</param>
    /// <param name="rng">Shared random instance.</param>
    /// <param name="maxGuesses">Max allowed guesses before game over (default 10).</param>
    public ClassicMode(int codeLength, System.Random rng, int maxGuesses = 10)
    {
        _codeLength = codeLength;
        _rng = rng;
        _maxGuesses = maxGuesses;
    }

    /// <summary>
    /// Runs the classic guess-and-feedback loop.
    /// </summary>
    public void Run()
    {
        var secret = Code.Random(_codeLength, _rng);

        Console.WriteLine("=== Wild — Classic Mode ===\n");
        Console.WriteLine($"A {_codeLength}-digit code has been generated (digits 0–9, repeats allowed).");
        Console.WriteLine($"You have {_maxGuesses} guesses. Enter digits separated by spaces (e.g. 3 7 1).\n");

        for (int round = 1; round <= _maxGuesses; round++)
        {
            Console.Write($"Guess {round}/{_maxGuesses}: ");
            string? input = Console.ReadLine();

            if (input == null) break; // stdin closed (piped input EOF)

            if (!TryParseCode(input, out Code? guess))
            {
                Console.WriteLine($"  Invalid input. Enter exactly {_codeLength} digits (0–9) separated by spaces.\n");
                round--; // don't count invalid input as a guess
                continue;
            }

            var feedback = ClueEvaluator.Evaluate(guess!, secret);
            Console.WriteLine($"  Feedback: {feedback}\n");

            // Win condition
            if (feedback.Correct == _codeLength)
            {
                Console.WriteLine($"✅ Correct! You cracked the code in {round} guess{(round == 1 ? "" : "es")}!");
                return;
            }
        }

        // Out of guesses
        Console.WriteLine($"❌ Out of guesses. The secret was: {secret}");
    }

    /// <summary>
    /// Parses a space-separated digit string into a Code (e.g. "3 7 1").
    /// Returns false if input is invalid.
    /// </summary>
    private bool TryParseCode(string? input, out Code? code)
    {
        code = null;
        if (string.IsNullOrWhiteSpace(input)) return false;

        var parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != _codeLength) return false;

        var digits = new int[_codeLength];
        for (int i = 0; i < _codeLength; i++)
        {
            if (!int.TryParse(parts[i], out int d) || d < 0 || d > 9)
                return false;
            digits[i] = d;
        }

        code = new Code(digits);
        return true;
    }
}
