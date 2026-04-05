namespace Wild.Core.Builder;

using Wild.Core.Config;
using Wild.Core.Models;
using Wild.Core.Solver;
using Wild.Core.Strategy;
using static Wild.Core.Builder.PositionalClueFactory;

/// <summary>
/// Builds a mixed clue set: positional/logical SpecialClues interleaved with regular
/// guess-feedback RegularClues.
///
/// Interleaving rule: on every even-indexed clue slot, attempt to inject a positional clue
/// (up to maxPositionalClues total). The rest are filled by RandomClueStrategy.
/// Positional selection uses the same category-variety mechanism as PositionalClueBuilder.
///
/// Design Pattern: Facade, Strategy (IClueStrategy dependency).
/// </summary>
public class HybridClueBuilder
{
    private readonly IClueStrategy       _strategy;
    private readonly int                 _maxPositionalClues;
    private readonly ClueQualityConfig   _config;
    private readonly int                 _codeLength;
    private readonly Random              _rng;

    private const int MaxClues        = 20;
    private const int ExactThreshold  = 2000;
    private const int SampleSize      = 500;
    private const int TopN            = 3;
    private const int MinElimination  = 2;
    private int RelaxThreshold => _codeLength + 2;

    public HybridClueBuilder(
        IClueStrategy strategy,
        int           maxPositionalClues,
        int           codeLength,
        Random        rng)
    {
        _strategy           = strategy ?? throw new ArgumentNullException(nameof(strategy));
        _maxPositionalClues = maxPositionalClues;
        _codeLength         = codeLength;
        _config             = ClueQualityConfig.ForLength(codeLength);
        _rng                = rng;
    }

    public List<IClue> Build(Code secret, CSPSolver solver, List<TaggedClue> positionalPool)
    {
        var clues              = new List<IClue>();
        var usedPatterns       = new HashSet<string>();
        var usedGuesses        = new HashSet<Code>();
        var remainingPositional = positionalPool.ToList();
        var usedCategories     = new Dictionary<string, int>();
        int positionalInjected = 0;

        while (solver.CandidateCount > 1)
        {
            if (clues.Count >= MaxClues)
                throw new InvalidOperationException(
                    $"Could not reduce to 1 candidate within {MaxClues} clues.");

            // ── Attempt positional injection on even-indexed slots ────────
            bool tryPositional = positionalInjected < _maxPositionalClues
                && remainingPositional.Count > 0
                && clues.Count % 2 == 0;

            if (tryPositional)
            {
                var pos = TryPickPositional(solver, remainingPositional, usedCategories);
                if (pos != null)
                {
                    solver.Apply(pos.Clue);
                    clues.Add(pos.Clue);
                    usedCategories[pos.Category] =
                        usedCategories.GetValueOrDefault(pos.Category, 0) + 1;
                    remainingPositional.Remove(pos);
                    positionalInjected++;
                    continue;
                }
            }

            // ── Regular clue via strategy (fallback if strategy returns null) ──
            var regular = _strategy.PickClue(
                solver.Candidates.ToList(), secret, usedPatterns, usedGuesses);

            if (regular == null)
                regular = FallbackClue(solver, secret, usedPatterns, usedGuesses);

            if (regular == null)
                throw new InvalidOperationException(
                    $"No valid clue found with {solver.CandidateCount} candidates remaining.");

            usedPatterns.Add(regular.PatternKey);
            usedGuesses.Add(regular.Guess);
            solver.Apply(regular);
            clues.Add(regular);
        }

        return clues;
    }

    // ── Positional selection: category variety + top-N random ────────────────
    private TaggedClue? TryPickPositional(
        CSPSolver solver, List<TaggedClue> remaining, Dictionary<string, int> usedCategories)
    {
        var scored = remaining
            .Select(tc => (tc, elim: solver.CandidateCount - solver.SimulateApply(tc.Clue)))
            .Where(x => x.elim >= MinElimination)
            .ToList();

        if (scored.Count == 0) return null;

        var groups = scored
            .GroupBy(x => x.tc.Category)
            .Select(g =>
            {
                var top = g.OrderByDescending(x => x.elim).Take(TopN).ToList();
                return (
                    Category:      g.Key,
                    UsedCount:     usedCategories.GetValueOrDefault(g.Key, 0),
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

    // ── Fallback regular clue (relaxed diversity) — mirrors MinClueBuilder ───
    private RegularClue? FallbackClue(
        CSPSolver solver, Code secret,
        HashSet<string> usedPatterns, HashSet<Code> usedGuesses)
    {
        bool relaxDiversity = solver.CandidateCount <= RelaxThreshold;
        var  candidates     = solver.Candidates.ToList();
        var  evalSet        = candidates.Count <= ExactThreshold
            ? candidates
            : SampleCandidates(candidates, SampleSize);

        RegularClue? best    = null;
        int          bestRem = int.MaxValue;

        for (int c = 0; c <= _codeLength; c++)
        for (int m = 0; m <= _codeLength - c; m++)
        {
            var testFb = new Feedback(c, m, _codeLength - c - m);
            if (!_config.IsAcceptable(testFb, _codeLength)) continue;
            if (!relaxDiversity && usedPatterns.Contains(testFb.PatternKey)) continue;

            var guess = PatternBasedClueBuilder.BuildGuess(secret, c, m, _rng);
            if (guess == null || usedGuesses.Contains(guess)) continue;

            var feedback = ClueEvaluator.Evaluate(guess, secret);
            if (!_config.IsAcceptable(feedback, _codeLength)) continue;

            int survivors = evalSet.Count(cand =>
                ClueEvaluator.Evaluate(guess, cand).Equals(feedback));

            int estRem = evalSet.Count < candidates.Count
                ? (int)((double)survivors / evalSet.Count * candidates.Count)
                : survivors;

            if (estRem < candidates.Count && estRem < bestRem)
            {
                bestRem = estRem;
                best    = new RegularClue(guess, feedback);
            }
        }

        return best;
    }

    private List<Code> SampleCandidates(List<Code> candidates, int k)
    {
        var sample = new List<Code>(k);
        for (int i = 0; i < candidates.Count; i++)
        {
            if (i < k) sample.Add(candidates[i]);
            else
            {
                int j = _rng.Next(i + 1);
                if (j < k) sample[j] = candidates[i];
            }
        }
        return sample;
    }
}
