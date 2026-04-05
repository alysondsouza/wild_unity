namespace Wild.Core.Modes;

using Wild.Core.Builder;
using Wild.Core.Models;
using Wild.Core.Solver;
using Wild.Core.Strategy;

/// <summary>
/// Puzzle Mode (Hybrid) — mixes positional/logical SpecialClues with regular
/// guess-feedback RegularClues.
///
/// Positional clues are injected on even-indexed slots (up to maxPositionalClues),
/// the rest are filled by RandomClueStrategy — the same engine used in Puzzle Mode.
/// </summary>
public class PuzzleModeHybrid : IGameMode
{
    private readonly int    _codeLength;
    private readonly Random _rng;
    private readonly int    _maxPositionalClues;

    public PuzzleModeHybrid(int codeLength, Random rng, int maxPositionalClues = 2)
    {
        _codeLength         = codeLength;
        _rng                = rng;
        _maxPositionalClues = maxPositionalClues;
    }

    public void Run()
    {
        var secret   = Code.Random(_codeLength, _rng);
        var solver   = new CSPSolver(_codeLength);
        var pool     = PositionalClueFactory.BuildPool(secret, _codeLength, _rng);
        var strategy = new RandomClueStrategy(_codeLength, _rng);
        var builder  = new HybridClueBuilder(strategy, _maxPositionalClues, _codeLength, _rng);

        Console.WriteLine("=== Wild — Puzzle Mode (Hybrid) ===\n");
        Console.WriteLine($"Code length: {_codeLength} digits (0–9, repeats allowed)");
        Console.WriteLine("Clues mix logical conditions with guess-feedback pairs.\n");

        List<IClue> clues;
        try
        {
            clues = builder.Build(secret, solver, pool);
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
