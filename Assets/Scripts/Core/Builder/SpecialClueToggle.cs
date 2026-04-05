namespace Wild.Core.Builder;

using Wild.Core.Models;
using Wild.Core.Solver;

/// <summary>
/// Feature flag that controls whether special clues are injected into a puzzle.
/// When enabled, attempts to inject one special clue if it eliminates enough candidates.
///
/// Design Pattern: Feature Toggle — decouples the feature from the core build loop.
/// Single Responsibility (SOLID — SRP): only decides if/when to inject a special clue.
/// </summary>
public class SpecialClueToggle
{
    public bool IsEnabled { get; }

    // Minimum candidates that must be eliminated for the clue to be accepted
    private readonly int _minElimination;

    /// <param name="enabled">Turns the feature on or off.</param>
    /// <param name="minElimination">Min candidates eliminated to accept the clue (default 2).</param>
    public SpecialClueToggle(bool enabled, int minElimination = 2)
    {
        if (minElimination < 1)
            throw new ArgumentOutOfRangeException(nameof(minElimination), "Must eliminate at least 1 candidate.");

        IsEnabled = enabled;
        _minElimination = minElimination;
    }

    /// <summary>
    /// Attempts to inject a special clue from the provided pool.
    /// Returns the first clue that meets the elimination threshold, or null if none qualify.
    /// </summary>
    /// <param name="solver">Current solver — used to simulate elimination count.</param>
    /// <param name="pool">List of candidate special clues to try.</param>
    public SpecialClue? TryInject(CSPSolver solver, List<SpecialClue> pool)
    {
        if (!IsEnabled) return null;

        foreach (var clue in pool)
        {
            int before = solver.CandidateCount;
            int after  = solver.SimulateApply(clue);
            int eliminated = before - after;

            // Accept only if it meaningfully reduces the candidate space
            if (eliminated >= _minElimination)
                return clue;
        }

        // No clue met the threshold
        return null;
    }
}
