namespace Wild.Core.Modes;

using Wild.Core.Builder;
using Wild.Core.Models;
using Wild.Core.Solver;

/// <summary>
/// Puzzle Mode (Positional) — all clues are logical/positional conditions.
/// No guess-feedback pairs. Pure deduction from rules about digit values and positions.
/// </summary>
public class PuzzleModePositional : IGameMode
{
    private readonly int    _codeLength;
    private readonly Random _rng;

    public PuzzleModePositional(int codeLength, Random rng)
    {
        _codeLength = codeLength;
        _rng        = rng;
    }

    public void Run()
    {
        var secret  = Code.Random(_codeLength, _rng);
        var solver  = new CSPSolver(_codeLength);
        var pool    = PositionalClueFactory.BuildPool(secret, _codeLength, _rng);
        var builder = new PositionalClueBuilder(_codeLength, _rng);

        Console.WriteLine("=== Wild — Puzzle Mode (Positional) ===\n");
        Console.WriteLine($"Code length: {_codeLength} digits (0–9, repeats allowed)");
        Console.WriteLine("All clues are logical conditions — no guesses involved.\n");

        List<SpecialClue> clues;
        try
        {
            clues = builder.Build(pool, solver);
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

        if (TryParseCode(input, out Code? guess) && guess!.Equals(secret))
            Console.WriteLine("✅ Correct! You cracked the code!");
        else
            Console.WriteLine($"❌ Not quite. The secret was: {secret}");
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
            if (!int.TryParse(parts[i], out int d) || d < 0 || d > 9) return false;
            digits[i] = d;
        }
        code = new Code(digits);
        return true;
    }
}
