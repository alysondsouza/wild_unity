using UnityEngine;
using TMPro;

namespace Wild.Game.Components
{
    /// <summary>
    /// Displays ✅🔄❌ feedback counts as coloured text labels.
    /// Used inside ClueCard_Regular and GuessHistoryRow.
    ///
    /// SOLID SRP: only responsible for showing feedback counts.
    /// </summary>
    public class FeedbackPips : MonoBehaviour
    {
        [SerializeField] private TMP_Text _correctText;
        [SerializeField] private TMP_Text _misplacedText;
        [SerializeField] private TMP_Text _wrongText;

        /// <summary>Updates all three pip counts at once.</summary>
        public void Populate(int correct, int misplaced, int wrong)
        {
            _correctText.text   = $"O {correct}";
            _misplacedText.text = $"? {misplaced}";
            _wrongText.text     = $"X {wrong}";
        }
    }
}