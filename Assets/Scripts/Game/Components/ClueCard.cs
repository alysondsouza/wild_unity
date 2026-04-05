using UnityEngine;
using TMPro;
using Wild.Game.Services;

namespace Wild.Game.Components
{
    /// <summary>
    /// Populates either a ClueCard_Regular or ClueCard_Special prefab
    /// from a ClueViewModel DTO.
    ///
    /// Attach to the root of both ClueCard prefabs.
    /// The Presenter calls Populate() after instantiating the prefab.
    ///
    /// SOLID SRP: only responsible for filling in one clue card's visuals.
    /// </summary>
    public class ClueCard : MonoBehaviour
    {
        [Header("Shared")]
        [SerializeField] private TMP_Text _clueNumberText;

        [Header("Regular Clue")]
        [SerializeField] private GameObject   _regularGroup;
        [SerializeField] private CodeInputRow _codeInputRow;
        [SerializeField] private FeedbackPips _feedbackPips;

        [Header("Special Clue")]
        [SerializeField] private GameObject _specialGroup;
        [SerializeField] private TMP_Text   _specialText;

        /// <summary>
        /// Fills this card from a ClueViewModel.
        /// Activates the correct group (Regular or Special) and hides the other.
        /// </summary>
        public void Populate(int clueNumber, ClueViewModel vm, int[] secretDigits)
        {
            if (_clueNumberText != null)
                _clueNumberText.text = clueNumber.ToString();

            if (vm.Type == ClueType.Regular)
            {
                _regularGroup?.SetActive(true);
                _specialGroup?.SetActive(false);

                // Show guess digits with tint feedback
                _codeInputRow.InitDisplay(vm.GuessDigits!, secretDigits);
                _feedbackPips.Populate(vm.Correct, vm.Misplaced, vm.Wrong);
            }
            else
            {
                _regularGroup?.SetActive(false);
                _specialGroup?.SetActive(true);
                _specialText.text = vm.Text ?? string.Empty;
            }
        }
    }
}