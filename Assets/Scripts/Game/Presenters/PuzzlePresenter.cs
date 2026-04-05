using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Wild.Game.Services;
using Wild.Game.Components;

namespace Wild.Game.Presenters
{
    /// <summary>
    /// Presenter for the Puzzle Game scene (modes 1, 2, 3).
    /// Reads GameConfig to instantiate the correct service,
    /// builds the clue list, and handles answer submission.
    ///
    /// Design Pattern: MVP — owns all UI references, zero game logic.
    /// SOLID SRP: only responsible for wiring the puzzle UI.
    /// SOLID DIP: depends on IGameService, not concrete services.
    /// </summary>
    public class PuzzlePresenter : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private GameConfig _gameConfig;

        [Header("Header")]
        [SerializeField] private TMP_Text _clueCountText;
        [SerializeField] private TMP_Text _modeLabel;
        [SerializeField] private TMP_Text _lengthLabel;
        [SerializeField] private Button   _backButton;

        [Header("Clue List")]
        [SerializeField] private Transform  _clueContainer;
        [SerializeField] private GameObject _clueCardRegularPrefab;
        [SerializeField] private GameObject _clueCardSpecialPrefab;

        [Header("Answer Panel")]
        [SerializeField] private CodeInputRow _codeInputRow;
        [SerializeField] private Button       _submitButton;

        [Header("Result Overlay")]
        [SerializeField] private GameObject _resultOverlay;
        [SerializeField] private TMP_Text   _resultIcon;
        [SerializeField] private TMP_Text   _resultText;
        [SerializeField] private TMP_Text   _secretText;
        [SerializeField] private Button     _playAgainButton;
        [SerializeField] private Button     _mainMenuButton;

        // Height per clue card in pixels — must match Layout Element preferred height on prefabs
        private const float ClueCardHeight = 110f;

        private IGameService _service;
        private int[]        _secretDigits;

        private void Start()
        {
            // Create the correct service based on selected mode
            _service = _gameConfig.CreateService();

            // Update header labels
            _modeLabel.text = _gameConfig.SelectedMode switch
            {
                GameMode.Puzzle     => "Puzzle Mode",
                GameMode.Positional => "Positional Puzzle",
                GameMode.Hybrid     => "Hybrid Puzzle",
                _                   => "Puzzle"
            };
            
            if (_lengthLabel != null)
                _lengthLabel.text = $"Length: {_gameConfig.CodeLength}";

            // Build clue cards
            var clues = _service.GetClues();
            if (clues != null)
            {
                for (int i = 0; i < clues.Count; i++)
                {
                    var vm     = clues[i];
                    var prefab = vm.Type == ClueType.Regular
                        ? _clueCardRegularPrefab
                        : _clueCardSpecialPrefab;

                    var go   = Instantiate(prefab, _clueContainer);
                    var card = go.GetComponent<ClueCard>();

                    // Placeholder secret — tints only work in Classic mode where secret is known
                    var placeholder = new int[_gameConfig.CodeLength];
                    card.Populate(i + 1, vm, placeholder);
                }

                StartCoroutine(ResizeContentNextFrame(_clueContainer.parent
                    .GetComponent<RectTransform>(), clues.Count));

                // ADD after the clue building loop:
                if (_clueCountText != null)
                    _clueCountText.text = $"{clues.Count} clues";
            }

            // Init answer input row
            _codeInputRow.InitInteractive(_gameConfig.CodeLength);

            // Wire buttons
            _submitButton.onClick.AddListener(OnSubmit);
            _backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
            _playAgainButton.onClick.AddListener(() => SceneManager.LoadScene("PuzzleGame"));
            _mainMenuButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

            // Hide result overlay
            _resultOverlay.SetActive(false);
        }

        private void OnSubmit()
        {
            var digits = _codeInputRow.GetDigits();
            var result = _service.SubmitAnswer(digits);
            if (result == null) return;

            _secretDigits = result.SecretDigits;
            ShowResult(result.IsCorrect, result.SecretDigits);
        }

        private void ShowResult(bool isCorrect, int[] secret)
        {
            _resultOverlay.SetActive(true);
            _resultIcon.text = isCorrect ? "✅" : "❌";
            _resultText.text = isCorrect
                ? "Correct! You cracked the code!"
                : "Not quite...";
            _secretText.text = isCorrect
                ? ""
                : $"The secret was: {string.Join(" ", secret)}";
        }

        private System.Collections.IEnumerator ResizeContentNextFrame(
            RectTransform contentRect, int clueCount)
        {
            yield return null;

            var fitter = contentRect.GetComponent<ContentSizeFitter>();
            if (fitter != null) fitter.enabled = false;

            // Measure actual height from first child instead of guessing
            float totalHeight = 0f;
            foreach (RectTransform child in _clueContainer)
                totalHeight += LayoutUtility.GetPreferredHeight(child) + 5f;

            contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, totalHeight + 20f);
        }
    }
}