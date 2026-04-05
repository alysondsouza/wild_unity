namespace Wild.Core.Solver;

using Wild.Core.Models;

/// <summary>
/// Constraint Satisfaction Problem (CSP) Solver.
/// Maintains the list of all possible codes and narrows it down
/// each time a new clue is applied.
///
/// Design Pattern: Single Responsibility (SOLID — SRP)
/// — only manages the candidate space, nothing else.
/// Works with any IClue via polymorphism (Open/Closed — SOLID OCP).
/// </summary>
public class CSPSolver
{
    // All codes still consistent with the clues given so far
    private List<Code> _candidates;

    public IReadOnlyList<Code> Candidates => _candidates.AsReadOnly();
    public int CandidateCount => _candidates.Count;

    /// <summary>
    /// Initialises the solver with every possible code for the given length.
    /// Total candidates = 10^length (e.g. length 3 = 1000 candidates)
    /// </summary>
    public CSPSolver(int codeLength)
    {
        if (codeLength < 3 || codeLength > 7)
            throw new ArgumentOutOfRangeException(nameof(codeLength), "Code length must be between 3 and 7.");

        _candidates = GenerateAllCodes(codeLength);
    }

    /// <summary>
    /// Applies a RegularClue to narrow the candidate list.
    /// Uses ClueEvaluator to check each candidate.
    /// </summary>
    public void Apply(RegularClue clue)
    {
        _candidates = clue.FilterWith(_candidates, ClueEvaluator.Evaluate);
    }

    /// <summary>
    /// Applies a SpecialClue to narrow the candidate list.
    /// </summary>
    public void Apply(SpecialClue clue)
    {
        _candidates = clue.Filter(_candidates);
    }

    /// <summary>
    /// Returns how many candidates would remain if this clue were applied,
    /// without actually modifying the candidate list.
    /// Used by MinClueBuilder to evaluate clue quality before committing.
    /// </summary>
    public int SimulateApply(RegularClue clue)
    {
        return clue.FilterWith(_candidates, ClueEvaluator.Evaluate).Count;
    }

    /// <summary>
    /// Returns how many candidates would remain if this special clue were applied.
    /// </summary>
    public int SimulateApply(SpecialClue clue)
    {
        return clue.Filter(_candidates).Count;
    }

    /// <summary>
    /// Generates every possible code of the given length (digits 0-9, repeats allowed).
    /// Uses iterative base-10 counting to avoid recursion overhead.
    /// </summary>
    private static List<Code> GenerateAllCodes(int length)
    {
        var all = new List<Code>();
        int total = (int)Math.Pow(10, length); // 10^length

        for (int i = 0; i < total; i++)
        {
            var digits = new int[length];

            // Extract each digit positionally (right to left)
            int value = i;
            for (int pos = length - 1; pos >= 0; pos--)
            {
                digits[pos] = value % 10;
                value /= 10;
            }

            all.Add(new Code(digits));
        }

        return all;
    }
}
