using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Wild.Game.Components
{
    /// <summary>
    /// A single digit widget with two modes:
    ///   Interactive — +/- buttons, player changes the value (used in answer input)
    ///   Display     — read-only, coloured background (used in clue cards and history)
    ///
    /// Design Pattern: Strategy-like mode switching via SetInteractive/SetDisplay.
    /// SOLID SRP: only responsible for one digit slot's visual state.
    /// </summary>
    public class DigitSlot : MonoBehaviour
    {
        [Header("Interactive Mode")]
        [SerializeField] private GameObject  _interactiveGroup;
        [SerializeField] private Button      _decrementButton;
        [SerializeField] private TMP_Text    _interactiveDigitText;
        [SerializeField] private Button      _incrementButton;

        [Header("Display Mode")]
        [SerializeField] private GameObject  _displayGroup;
        [SerializeField] private Image       _background;
        [SerializeField] private TMP_Text    _displayDigitText;

        // Colours for display mode feedback
        private static readonly Color CorrectColor   = new Color(0.30f, 0.69f, 0.31f); // green  #4CAF50
        private static readonly Color MisplacedColor = new Color(1.00f, 0.76f, 0.03f); // yellow #FFC107
        private static readonly Color WrongColor     = new Color(0.62f, 0.62f, 0.62f); // grey   #9E9E9E

        private int _value;

        // ── Interactive Mode ─────────────────────────────────────────────

        /// <summary>Shows the interactive +/- group. Hides display group.</summary>
        public void SetInteractive(int initialValue = 0)
        {
            _value = Mathf.Clamp(initialValue, 0, 9);
            _interactiveGroup.SetActive(true);
            _displayGroup.SetActive(false);

            UpdateInteractiveText();

            // Wire buttons (remove old listeners first to avoid duplicates on re-init)
            _decrementButton.onClick.RemoveAllListeners();
            _incrementButton.onClick.RemoveAllListeners();
            _decrementButton.onClick.AddListener(Decrement);
            _incrementButton.onClick.AddListener(Increment);
        }

        /// <summary>Returns the current digit value. Only valid in interactive mode.</summary>
        public int GetValue() => _value;

        private void Increment()
        {
            _value = (_value + 1) % 10; // wraps 9 → 0
            UpdateInteractiveText();
        }

        private void Decrement()
        {
            _value = (_value + 9) % 10; // wraps 0 → 9
            UpdateInteractiveText();
        }

        private void UpdateInteractiveText()
            => _interactiveDigitText.text = _value.ToString();

        // ── Display Mode ─────────────────────────────────────────────────

        /// <summary>
        /// Shows the display group with a coloured background.
        /// Hides interactive group.
        /// </summary>
        public void SetDisplay(int digit, DigitResult result)
        {
            _interactiveGroup.SetActive(false);
            _displayGroup.SetActive(true);

            _displayDigitText.text = digit.ToString();
            _background.color      = result switch
            {
                DigitResult.Correct   => CorrectColor,
                DigitResult.Misplaced => MisplacedColor,
                DigitResult.Wrong     => WrongColor,
                _                     => WrongColor
            };
        }
    }

    /// <summary>
    /// The result for a single digit position — drives the tint colour in display mode.
    /// </summary>
    public enum DigitResult
    {
        Correct,    // green  — right digit, right position
        Misplaced,  // yellow — right digit, wrong position
        Wrong       // grey   — digit not in code
    }
}