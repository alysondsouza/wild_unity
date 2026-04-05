using UnityEngine;
using Wild.Game.Services;

namespace Wild.Game
{
    /// <summary>
    /// ScriptableObject that carries game settings between scenes.
    /// Set by MainMenuPresenter, read by PuzzlePresenter and ClassicPresenter.
    /// Design Pattern: ScriptableObject as data container — no singletons needed.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Wild/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Mode & Length")]
        public GameMode SelectedMode    = GameMode.Puzzle;
        public int      CodeLength      = 4;

        [Header("Classic Mode")]
        public int MaxGuesses           = 10;

        [Header("Hybrid Mode")]
        public int MaxPositionalClues   = 2;

        [Header("Random Seed (0 = random each time)")]
        public int Seed                 = 0;

        /// <summary>Returns a seeded Random if Seed > 0, otherwise truly random.</summary>
        public System.Random GetRandom()
            => Seed > 0 ? new System.Random(Seed) : new System.Random();

        /// <summary>
        /// Factory — creates the correct IGameService for the selected mode.
        /// Keeps mode-switching out of Presenters (SOLID OCP).
        /// </summary>
        public IGameService CreateService()
        {
            var rng = GetRandom();
            return SelectedMode switch
            {
                GameMode.Puzzle     => new PuzzleGameService(CodeLength, rng),
                GameMode.Positional => new PuzzlePositionalGameService(CodeLength, rng),
                GameMode.Hybrid     => new PuzzleHybridGameService(CodeLength, rng, MaxPositionalClues),
                GameMode.Classic    => new ClassicGameService(CodeLength, rng, MaxGuesses),
                _                   => throw new System.ArgumentOutOfRangeException(nameof(SelectedMode))
            };
        }
    }

    public enum GameMode
    {
        Puzzle     = 1,
        Positional = 2,
        Hybrid     = 3,
        Classic    = 4
    }
}