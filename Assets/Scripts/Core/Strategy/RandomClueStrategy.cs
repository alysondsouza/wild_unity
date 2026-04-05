namespace Wild.Core.Strategy;

using Wild.Core.Config;
using Wild.Core.Models;

/// <summary>
/// Selects a feedback pattern then constructs a guess directly from the secret.
/// Uses sampled simulation to estimate elimination for large candidate spaces.
///
/// Design Pattern: Strategy (implements IClueStrategy)
/// </summary>
public class RandomClueStrategy : IClueStrategy
{
    private readonly ClueQualityConfig _config;
    private readonly System.Random _rng;
    private readonly int _codeLength;

    private const int ExactThreshold   = 2000;
    private const int SampleSize       = 500;
    private const double AllWrongChance = 0.25;

    public RandomClueStrategy(int codeLength, System.Random rng)
    {
        _codeLength = codeLength;
        _config     = ClueQualityConfig.ForLength(codeLength);
        _rng        = rng;
    }

    // Named record — avoids raw tuple field access issues
    private record ClueOption(string Pattern, Code Guess, Feedback Fb, int EstRem);

    public RegularClue? PickClue(List<Code> candidates, Code secret, HashSet<string> usedPatterns, HashSet<Code> usedGuesses)
    {
        var evalSet = candidates.Count <= ExactThreshold
            ? candidates
            : ReservoirSample(candidates, SampleSize);

        var options = BuildOptions(secret, usedPatterns, usedGuesses, evalSet, candidates.Count);
        if (options.Count == 0) return null;

        var pick = SelectByPreference(options);
        return new RegularClue(pick.Guess, pick.Fb);
    }

    private List<ClueOption> BuildOptions(
        Code secret, HashSet<string> usedPatterns, HashSet<Code> usedGuesses,
        List<Code> evalSet, int totalCount)
    {
        var options = new List<ClueOption>();

        for (int c = 0; c <= _codeLength; c++)
        for (int m = 0; m <= _codeLength - c; m++)
        {
            var testFb = new Feedback(c, m, _codeLength - c - m);
            if (!_config.IsAcceptable(testFb, _codeLength)) continue;
            if (usedPatterns.Contains(testFb.PatternKey))   continue;

            var guess = PatternBasedClueBuilder.BuildGuess(secret, c, m, _rng);
            if (guess == null) continue;
            if (usedGuesses.Contains(guess))                 continue;

            var feedback = ClueEvaluator.Evaluate(guess, secret);
            if (!_config.IsAcceptable(feedback, _codeLength)) continue;
            if (usedPatterns.Contains(feedback.PatternKey))   continue;

            int survivors = evalSet.Count(cand =>
                ClueEvaluator.Evaluate(guess, cand).Equals(feedback));

            int estRem = evalSet.Count < totalCount
                ? (int)((double)survivors / evalSet.Count * totalCount)
                : survivors;

            if (estRem < totalCount)
                options.Add(new ClueOption(feedback.PatternKey, guess, feedback, estRem));
        }

        return options.OrderBy(x => x.EstRem).ToList();
    }

    private ClueOption SelectByPreference(List<ClueOption> options)
    {
        var preferred = options.Where(x => x.Fb.Correct == 0 && x.Fb.Misplaced == 1).ToList();
        var allWrong  = options.Where(x => x.Fb.Correct == 0 && x.Fb.Misplaced == 0).ToList();

        if (preferred.Count > 0)
            return preferred[_rng.Next(preferred.Count)];
        if (allWrong.Count > 0 && _rng.NextDouble() < AllWrongChance)
            return allWrong[_rng.Next(allWrong.Count)];

        return options[0];
    }

    /// <summary>
    /// Reservoir sampling — O(n) time, O(k) space. Avoids sorting the full candidate list.
    /// </summary>
    private List<Code> ReservoirSample(List<Code> candidates, int k)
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
