using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Wild.Game.Services;
using Wild.Game.Components;

namespace Wild.Game.Presenters
{
    /// <summary>
    /// Presenter for the Classic Game scene (mode 4).
    /// Player guesses the secret code — feedback given after each guess.
    ///
    /// Design Pattern: MVP — owns all UI references, zero game logic.
    /// SOLID SRP: only responsible for wiring the classic mode UI.
    /// SOLID DIP: depends on IGameService, not ClassicGameService directly.
    /// </summary>
    public class ClassicPresenter : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private GameConfig _gameConfig;

        [Header("Header")]
        [SerializeField] private TMP_Text _guessCounterText;
        [SerializeField] private Button   _backButton;

        [Header("Guess History")]
        [SerializeField] private Transform  _historyContainer;
        [SerializeField] private GameObject _guessHistoryRowPrefab;
        [SerializeField] private ScrollRect _historyScrollRect;

        [Header("Input Panel")]
        [SerializeField] private CodeInputRow _codeInputRow;
        [SerializeField] private Button       _guessButton;

        [Header("Result Overlay")]
        [SerializeField] private GameObject _resultOverlay;
        [SerializeField] private TMP_Text   _resultIcon;
        [SerializeField] private TMP_Text   _resultText;
        [SerializeField] private TMP_Text   _secretText;
        [SerializeField] private Button     _playAgainButton;
        [SerializeField] private Button     _mainMenuButton;

        private IGameService _service;
        private int          _guessesUsed;
        private int          _maxGuesses;
        private int[]        _lastSecret;

        private void Start()
        {
            _service     = _gameConfig.CreateService();
            _guessesUsed = 0;
            _maxGuesses  = _gameConfig.MaxGuesses;

            // Init input row
            _codeInputRow.InitInteractive(_gameConfig.CodeLength);

            // Update counter
            UpdateCounter();

            // Wire buttons
            _guessButton.onClick.AddListener(OnGuess);
            _backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
            _playAgainButton.onClick.AddListener(() => SceneManager.LoadScene("ClassicGame"));
            _mainMenuButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

            // Hide result overlay
            _resultOverlay.SetActive(false);
        }

        private void OnGuess()
        {
            var digits = _codeInputRow.GetDigits();
            var result = _service.SubmitGuess(digits);
            if (result == null) return;

            _guessesUsed = result.GuessesUsed;
            _lastSecret  = result.SecretDigits;

            // Add history row
            AddHistoryRow(digits, result);

            // Scroll to bottom after adding row
            StartCoroutine(ScrollToBottom());

            // Reset input row for next guess
            _codeInputRow.InitInteractive(_gameConfig.CodeLength);

            // Update counter
            UpdateCounter();

            // Check game over
            if (result.IsWon || result.IsOutOfGuesses)
                ShowResult(result.IsWon, result.SecretDigits);
        }

        private void AddHistoryRow(int[] digits, ClassicGuessResult result)
        {
            var go  = Instantiate(_guessHistoryRowPrefab, _historyContainer);
            var row = go.GetComponent<GuessHistoryRow>();
            if (row != null)
                row.Populate(digits, result.Correct, result.Misplaced, result.Wrong,
                    result.SecretDigits.Length > 0 ? result.SecretDigits : new int[digits.Length]);
        }

        private void UpdateCounter()
            => _guessCounterText.text = $"Guess {_guessesUsed} / {_maxGuesses}";

        private void ShowResult(bool isWon, int[] secret)
        {
            _resultOverlay.SetActive(true);
            _guessButton.interactable = false;
            _resultIcon.text  = isWon ? "✅" : "❌";
            _resultText.text  = isWon
                ? $"You cracked it in {_guessesUsed} guess{(_guessesUsed == 1 ? "" : "es")}!"
                : "Out of guesses!";
            _secretText.text  = $"The secret was: {string.Join(" ", secret)}";
        }

        private System.Collections.IEnumerator ScrollToBottom()
        {
            // Wait one frame for layout to update
            yield return null;
            _historyScrollRect.verticalNormalizedPosition = 0f;
        }
    }
}