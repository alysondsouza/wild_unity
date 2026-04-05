namespace Wild.Core.Builder;

using Wild.Core.Config;
using Wild.Core.Models;
using Wild.Core.Solver;
using Wild.Core.Strategy;

/// <summary>
/// Orchestrates the minimum set of clues needed to reduce candidates to exactly 1.
///
/// Uses sampled simulation for large candidate spaces to stay fast at length 7.
/// Exact simulation used when candidates are few (below ExactThreshold).
///
/// Design Pattern: Facade.
/// Dependency Inversion (SOLID — DIP): depends on IClueStrategy.
/// </summary>
public class MinClueBuilder
{
    private readonly IClueStrategy _strategy;
    private readonly SpecialClueToggle _specialToggle;
    private readonly List<SpecialClue> _specialCluePool;
    private readonly ClueQualityConfig _config;
    private readonly int _codeLength;
    private readonly System.Random _rng;

    private const int MaxClues        = 20;
    private const int ExactThreshold  = 2000;
    private const int SampleSize      = 500;
    private int RelaxThreshold => _codeLength + 2;

    public MinClueBuilder(
        IClueStrategy strategy,
        SpecialClueToggle specialToggle,
        List<SpecialClue> specialCluePool,
        int codeLength,
        System.Random rng)
    {
        _strategy        = strategy        ?? throw new ArgumentNullException(nameof(strategy));
        _specialToggle   = specialToggle   ?? throw new ArgumentNullException(nameof(specialToggle));
        _specialCluePool = specialCluePool ?? new List<SpecialClue>();
        _codeLength      = codeLength;
        _config          = ClueQualityConfig.ForLength(codeLength);
        _rng             = rng;
    }

    public List<IClue> Build(Code secret, CSPSolver solver)
    {
        var clues        = new List<IClue>();
        var usedPatterns = new HashSet<string>();
        var usedGuesses  = new HashSet<Code>();
        bool specialInjected = false;

        while (solver.CandidateCount > 1)
        {
            if (clues.Count >= MaxClues)
                throw new InvalidOperationException(
                    $"Could not reduce to 1 candidate within {MaxClues} clues.");

            // --- Special clue (once only) ---
            if (!specialInjected && _specialCluePool.Count > 0)
            {
                var special = _specialToggle.TryInject(solver, _specialCluePool);
                if (special != null)
                {
                    solver.Apply(special);
                    clues.Add(special);
                    specialInjected = true;
                    continue;
                }
            }

            // --- Pass 1: strategy ---
            var clue = _strategy.PickClue(solver.Candidates.ToList(), secret, usedPatterns, usedGuesses);

            // --- Pass 2: fallback with relaxed diversity ---
            if (clue == null)
                clue = FallbackClue(solver, secret, usedPatterns, usedGuesses);

            if (clue == null)
                throw new InvalidOperationException(
                    $"No valid clue found with {solver.CandidateCount} candidates remaining.");

            usedPatterns.Add(clue.PatternKey);
            usedGuesses.Add(clue.Guess);
            solver.Apply(clue);
            clues.Add(clue);
        }

        return clues;
    }

    private RegularClue? FallbackClue(
        CSPSolver solver, Code secret,
        HashSet<string> usedPatterns, HashSet<Code> usedGuesses)
    {
        bool relaxDiversity = solver.CandidateCount <= RelaxThreshold;
        var candidates      = solver.Candidates.ToList();

        // Sample for large spaces, exact for small
        var evalSet = candidates.Count <= ExactThreshold
            ? candidates
            : SampleCandidates(candidates, SampleSize);

        RegularClue? best   = null;
        int          bestRem = int.MaxValue;

        for (int c = 0; c <= _codeLength; c++)
        for (int m = 0; m <= _codeLength - c; m++)
        {
            var testFb = new Feedback(c, m, _codeLength - c - m);
            if (!_config.IsAcceptable(testFb, _codeLength)) continue;
            if (!relaxDiversity && usedPatterns.Contains(testFb.PatternKey)) continue;

            var guess = PatternBasedClueBuilder.BuildGuess(secret, c, m, _rng);
            if (guess == null) continue;
            if (usedGuesses.Contains(guess)) continue;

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

    /// <summary>
    /// Reservoir sampling — O(n) time, O(k) space.
    /// Avoids allocating a full-length index list (up to 80 MB at length 7).
    /// </summary>
    private List<Code> SampleCandidates(List<Code> candidates, int k)
    {
        var sample = new List<Code>(k);
        for (int i = 0; i < candidates.Count; i++)
        {
            if (i < k)
            {
                sample.Add(candidates[i]);
            }
            else
            {
                int j = _rng.Next(i + 1);
                if (j < k) sample[j] = candidates[i];
            }
        }
        return sample;
    }
}
