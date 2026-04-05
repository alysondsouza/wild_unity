using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Wild.Game;

namespace Wild.Game.Presenters
{
    /// <summary>
    /// Presenter for the Main Menu scene.
    /// Reads player selections, writes to GameConfig, loads the correct game scene.
    /// Design Pattern: MVP — this is the Presenter, GameConfig is the Model.
    /// SOLID SRP: only wires the main menu UI to GameConfig.
    /// </summary>
    public class MainMenuPresenter : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private GameConfig _gameConfig;

        [Header("Mode Buttons")]
        [SerializeField] private Button _mode1Button;
        [SerializeField] private Button _mode2Button;
        [SerializeField] private Button _mode3Button;
        [SerializeField] private Button _mode4Button;

        [Header("Length")]
        [SerializeField] private Slider   _lengthSlider;
        [SerializeField] private TMP_Text _lengthValueText;

        [Header("Play")]
        [SerializeField] private Button _playButton;

        private const string PuzzleSceneName  = "PuzzleGame";
        private const string ClassicSceneName = "ClassicGame";

        private void Start()
        {
            _lengthSlider.minValue     = 3;
            _lengthSlider.maxValue     = 7;
            _lengthSlider.wholeNumbers = true;
            _lengthSlider.value        = _gameConfig.CodeLength;
            _lengthValueText.text      = _gameConfig.CodeLength.ToString();

            _mode1Button.onClick.AddListener(() => SelectMode(GameMode.Puzzle));
            _mode2Button.onClick.AddListener(() => SelectMode(GameMode.Positional));
            _mode3Button.onClick.AddListener(() => SelectMode(GameMode.Hybrid));
            _mode4Button.onClick.AddListener(() => SelectMode(GameMode.Classic));

            _lengthSlider.onValueChanged.AddListener(OnLengthChanged);
            _playButton.onClick.AddListener(OnPlay);

            UpdateModeButtonVisuals();
        }

        private void SelectMode(GameMode mode)
        {
            _gameConfig.SelectedMode = mode;
            UpdateModeButtonVisuals();
        }

        private void OnLengthChanged(float value)
        {
            _gameConfig.CodeLength = (int)value;
            _lengthValueText.text  = _gameConfig.CodeLength.ToString();
        }

        private void OnPlay()
        {
            string sceneName = _gameConfig.SelectedMode == GameMode.Classic
                ? ClassicSceneName
                : PuzzleSceneName;
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// Dims the active mode button so the player can see which is selected.
        /// Phase 7 will replace this with proper colour transitions.
        /// </summary>
        private void UpdateModeButtonVisuals()
        {
            _mode1Button.interactable = _gameConfig.SelectedMode != GameMode.Puzzle;
            _mode2Button.interactable = _gameConfig.SelectedMode != GameMode.Positional;
            _mode3Button.interactable = _gameConfig.SelectedMode != GameMode.Hybrid;
            _mode4Button.interactable = _gameConfig.SelectedMode != GameMode.Classic;
        }
    }
}