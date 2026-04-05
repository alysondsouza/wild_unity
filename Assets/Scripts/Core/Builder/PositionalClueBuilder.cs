namespace Wild.Core.Builder;

using Wild.Core.Models;
using Wild.Core.Solver;
using static Wild.Core.Builder.PositionalClueFactory;

/// <summary>
/// Builds the minimum set of positional/logical SpecialClues that uniquely identify a secret.
///
/// Variety mechanism (mirrors RandomClueStrategy's diversity enforcement):
///   - Clues are tagged by category (Parity, Range, Comparison, Count, SumParity, Contains).
///   - Always prefer the least-used category first.
///   - Within the chosen category, pick randomly from the top-N highest-eliminating clues.
///   - When candidates are few (≤ RelaxThreshold), skip variety and pick the best eliminating.
///
/// Design Pattern: Builder / Facade.
/// </summary>
public class PositionalClueBuilder
{
    private const int MaxClues = 30;
    private const int TopN     = 3;   // random pick from top-N per category

    private readonly int    _codeLength;
    private readonly Random _rng;

    private int RelaxThreshold => _codeLength + 2;

    public PositionalClueBuilder(int codeLength, Random rng)
    {
        _codeLength = codeLength;
        _rng        = rng;
    }

    public List<SpecialClue> Build(List<TaggedClue> pool, CSPSolver solver)
    {
        var clues         = new List<SpecialClue>();
        var remaining     = pool.ToList();
        var usedCategories = new Dictionary<string, int>();

        while (solver.CandidateCount > 1)
        {
            if (clues.Count >= MaxClues)
                throw new InvalidOperationException(
                    $"Could not uniquely identify the code within {MaxClues} positional clues.");

            bool relax = solver.CandidateCount <= RelaxThreshold;

            var pick = relax
                ? PickBestEliminating(solver, remaining)
                : PickWithVariety(solver, remaining, usedCategories);

            if (pick == null)
                throw new InvalidOperationException(
                    "No positional clue can further reduce candidates. " +
                    "The current pool cannot uniquely identify the secret.");

            solver.Apply(pick.Clue);
            clues.Add(pick.Clue);
            usedCategories[pick.Category] = usedCategories.GetValueOrDefault(pick.Category, 0) + 1;
            remaining.Remove(pick);
        }

        return clues;
    }

    // ── Relax path: simply the best-eliminating clue regardless of category ──
    private TaggedClue? PickBestEliminating(CSPSolver solver, List<TaggedClue> remaining)
        => remaining
            .Select(tc => (tc, elim: solver.CandidateCount - solver.SimulateApply(tc.Clue)))
            .Where(x => x.elim > 0)
            .OrderByDescending(x => x.elim)
            .Select(x => x.tc)
            .FirstOrDefault();

    // ── Normal path: least-used category → random pick from top-N ────────────
    private TaggedClue? PickWithVariety(
        CSPSolver solver, List<TaggedClue> remaining, Dictionary<string, int> usedCategories)
    {
        var scored = remaining
            .Select(tc => (tc, elim: solver.CandidateCount - solver.SimulateApply(tc.Clue)))
            .Where(x => x.elim > 0)
            .ToList();

        if (scored.Count == 0) return null;

        // Group by category; sort groups by (least used, then best top candidate)
        var groups = scored
            .GroupBy(x => x.tc.Category)
            .Select(g =>
            {
                var top = g.OrderByDescending(x => x.elim).Take(TopN).ToList();
                return (
                    Category:  g.Key,
                    UsedCount: usedCategories.GetValueOrDefault(g.Key, 0),
                    TopCandidates: top
                );
            })
            .OrderBy(g => g.UsedCount)
            .ThenByDescending(g => g.TopCandidates[0].elim)
            .ToList();

        if (groups.Count == 0) return null;

        var group = groups[0];
        var pick  = group.TopCandidates[_rng.Next(group.TopCandidates.Count)];
        return pick.tc;
    }
}
