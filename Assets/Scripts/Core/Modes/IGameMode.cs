namespace Wild.Core.Modes;

/// <summary>
/// Common interface for all game modes.
/// Each mode owns its own game loop — the core engine is shared.
///
/// Design Pattern: Strategy + Template (SOLID — OCP, DIP)
/// — PuzzleMode and ClassicMode are interchangeable here.
/// Program.cs depends on this interface, not a concrete mode.
/// </summary>
public interface IGameMode
{
    /// <summary>
    /// Starts and runs the full game loop.
    /// Returns when the game is over (puzzle displayed or player wins/loses).
    /// </summary>
    void Run();
}
