namespace Wild.Core.Modes;

using Wild.Core.Builder;
using Wild.Core.Models;
using Wild.Core.Solver;
using Wild.Core.Strategy;

/// <summary>
/// Mode A — Puzzle Mode.
/// The system generates a secret, builds the minimum clue set,
/// and presents them to the player to deduce the answer.
/// </summary>
public class PuzzleMode : IGameMode
{
    private readonly int _codeLength;
    private readonly System.Random _rng;
    private readonly SpecialClueToggle _specialToggle;

    public PuzzleMode(int codeLength, System.Random rng, SpecialClueToggle specialToggle)
    {
        _codeLength    = codeLength;
        _rng           = rng;
        _specialToggle = specialToggle;
    }

    public void Run()
    {
        var secret   = Code.Random(_codeLength, _rng);
        var solver   = new CSPSolver(_codeLength);
        var strategy = new RandomClueStrategy(_codeLength, _rng);
        var pool     = BuildSpecialCluePool(secret);
        var builder  = new MinClueBuilder(strategy, _specialToggle, pool, _codeLength, _rng);

        Console.WriteLine("=== Wild — Puzzle Mode ===\n");
        Console.WriteLine($"Code length: {_codeLength} digits (0–9, repeats allowed)\n");

        List<IClue> clues;
        try
        {
            clues = builder.Build(secret, solver);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"[Error] Could not build puzzle: {ex.Message}");
            return;
        }

        Console.WriteLine("Clues:");
        for (int i = 0; i < clues.Count; i++)
            Console.WriteLine($"  {i + 1}. {clues[i].Display()}");

        Console.WriteLine("\nCan you crack the code?");
        Console.Write("Your answer: ");
        string? input = Console.ReadLine();

        if (TryParseCode(input, out Code? playerGuess) && playerGuess!.Equals(secret))
            Console.WriteLine("✅ Correct! You cracked the code!");
        else
            Console.WriteLine($"❌ Not quite. The secret was: {secret}");
    }

    private List<SpecialClue> BuildSpecialCluePool(Code secret)
    {
        var pool = new List<SpecialClue>();

        string parity = secret.Digits[0] % 2 == 0 ? "even" : "odd";
        pool.Add(new SpecialClue(
            $"The first digit is {parity}.",
            code => code.Digits[0] % 2 == secret.Digits[0] % 2));

        int targetDigit = secret.Digits[_codeLength / 2];
        pool.Add(new SpecialClue(
            $"The code contains the digit {targetDigit}.",
            code => code.Digits.Contains(targetDigit)));

        if (secret.Digits[0] != secret.Digits[_codeLength - 1])
        {
            bool firstGreater = secret.Digits[0] > secret.Digits[_codeLength - 1];
            string relation   = firstGreater ? "greater than" : "less than";
            pool.Add(new SpecialClue(
                $"The first digit is {relation} the last digit.",
                code => firstGreater
                    ? code.Digits[0] > code.Digits[_codeLength - 1]
                    : code.Digits[0] < code.Digits[_codeLength - 1]));
        }

        return pool;
    }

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
