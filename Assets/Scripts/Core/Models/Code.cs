namespace Wild.Core.Models;

/// <summary>
/// Represents a fixed-length digit combination (e.g. 3-7 digits, 0-9, repeats allowed).
/// Immutable — digits cannot change after creation.
/// </summary>
public class Code
{
    // Read-only array of digits
    public int[] Digits { get; }
    public int Length => Digits.Length;

    /// <summary>
    /// Creates a Code from an existing digit array.
    /// Throws if any digit is out of range 0-9.
    /// </summary>
    public Code(int[] digits)
    {
        if (digits == null || digits.Length == 0)
            throw new ArgumentException("Code must have at least one digit.");

        foreach (var d in digits)
            if (d < 0 || d > 9)
                throw new ArgumentOutOfRangeException(nameof(digits), "Digits must be between 0 and 9.");

        // Defensive copy — caller cannot mutate internal state
        Digits = (int[])digits.Clone();
    }

    /// <summary>
    /// Generates a random Code of the given length using System.Random.
    /// </summary>
    public static Code Random(int length, System.Random rng)
    {
        if (length < 3 || length > 7)
            throw new ArgumentOutOfRangeException(nameof(length), "Code length must be between 3 and 7.");

        var digits = new int[length];
        for (int i = 0; i < length; i++)
            digits[i] = rng.Next(0, 10); // 0 inclusive, 10 exclusive

        return new Code(digits);
    }

    /// <summary>
    /// Value equality — two Codes are equal if all digits match.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not Code other) return false;
        return Digits.SequenceEqual(other.Digits);
    }

    public override int GetHashCode()
    {
        int hash = 17;
        foreach (var d in Digits) hash = hash * 31 + d;
        return hash;
    }

    // Human-readable display e.g. "3 7 1"
    public override string ToString() => string.Join(" ", Digits);
}
