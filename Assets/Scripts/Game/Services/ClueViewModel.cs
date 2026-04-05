using System;

namespace Wild.Game.Services
{
    /// <summary>
    /// DTO — carries clue data from a Service to a Presenter.
    /// Presenters never touch IClue, RegularClue, or SpecialClue directly.
    /// Design Pattern: DTO. SOLID DIP — Presenters depend on this simple shape.
    /// </summary>
    public class ClueViewModel
    {
        public ClueType Type        { get; set; }

        // Regular clue fields
        public int[]?   GuessDigits { get; set; }
        public int      Correct     { get; set; }
        public int      Misplaced   { get; set; }
        public int      Wrong       { get; set; }

        // Special clue fields
        public string?  Text        { get; set; }
    }

    /// <summary>Tells the Presenter which ClueCard prefab to instantiate.</summary>
    public enum ClueType
    {
        Regular,  // ClueCard_Regular: guess digits + feedback pips
        Special   // ClueCard_Special: icon + text
    }
}