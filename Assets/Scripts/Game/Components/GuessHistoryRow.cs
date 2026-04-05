using UnityEngine;
using TMPro;
using Wild.Game.Components;

namespace Wild.Game.Components
{
    /// <summary>
    /// A single row in the Classic Mode guess history.
    /// Shows the guess digits (tinted) + feedback counts.
    ///
    /// Reuses CodeInputRow in display mode — same prefab, different data.
    /// SOLID SRP: only responsible for displaying one guess result row.
    /// </summary>
    public class GuessHistoryRow : MonoBehaviour
    {
        [SerializeField] private CodeInputRow _codeInputRow;
        [SerializeField] private TMP_Text     _correctText;
        [SerializeField] private TMP_Text     _misplacedText;
        [SerializeField] private TMP_Text     _wrongText;

        /// <summary>
        /// Populates this row with guess digits (tinted) and feedback counts.
        /// secretDigits is needed to resolve per-digit tint colours.
        /// </summary>
        public void Populate(int[] guessDigits, int correct, int misplaced, int wrong,
            int[] secretDigits)
        {
            _codeInputRow.InitDisplay(guessDigits, secretDigits);
            _correctText.text   = $"O {correct}";
            _misplacedText.text = $"? {misplaced}";
            _wrongText.text     = $"X {wrong}";
        }
    }
}