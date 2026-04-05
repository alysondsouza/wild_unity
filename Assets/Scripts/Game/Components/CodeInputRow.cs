using System.Collections.Generic;
using UnityEngine;
using Wild.Core.Models;

namespace Wild.Game.Components
{
    /// <summary>
    /// A horizontal row of DigitSlots.
    /// Supports two modes:
    ///   Interactive — player inputs digits via +/- buttons
    ///   Display     — shows a guess with coloured feedback tints
    ///
    /// SOLID SRP: only manages a row of DigitSlots, nothing else.
    /// </summary>
    public class CodeInputRow : MonoBehaviour
    {
        [SerializeField] private RectTransform _slotsContainer;
        [SerializeField] private GameObject _digitSlotPrefab;

        private readonly List<DigitSlot> _slots = new List<DigitSlot>();

        // ── Interactive Mode ─────────────────────────────────────────────

        /// <summary>
        /// Instantiates N DigitSlots in interactive mode.
        /// Call this from the Presenter at scene start for answer input rows.
        /// </summary>
        public void InitInteractive(int digitCount)
        {
            SpawnSlots(digitCount);
            foreach (var slot in _slots)
                slot.SetInteractive(0);
        }

        /// <summary>Returns the current digit values. Only valid in interactive mode.</summary>
        public int[] GetDigits()
        {
            var digits = new int[_slots.Count];
            for (int i = 0; i < _slots.Count; i++)
                digits[i] = _slots[i].GetValue();
            return digits;
        }

        // ── Display Mode ─────────────────────────────────────────────────

        /// <summary>
        /// Instantiates N DigitSlots in display mode with feedback tints.
        /// Uses two-pass Mastermind algorithm to resolve per-digit colours:
        ///   Pass 1 — mark correct positions (green)
        ///   Pass 2 — mark misplaced digits (yellow), rest are wrong (grey)
        /// </summary>
        public void InitDisplay(int[] guessDigits, int[] secretDigits)
        {
            int length  = guessDigits.Length;
            SpawnSlots(length);

            var results        = new DigitResult[length];
            var secretMatched  = new bool[length];
            var guessMatched   = new bool[length];

            // Pass 1: correct positions
            for (int i = 0; i < length; i++)
            {
                if (guessDigits[i] == secretDigits[i])
                {
                    results[i]       = DigitResult.Correct;
                    secretMatched[i] = true;
                    guessMatched[i]  = true;
                }
            }

            // Pass 2: misplaced digits
            for (int i = 0; i < length; i++)
            {
                if (guessMatched[i]) continue;
                results[i] = DigitResult.Wrong; // default

                for (int j = 0; j < length; j++)
                {
                    if (secretMatched[j]) continue;
                    if (guessDigits[i] == secretDigits[j])
                    {
                        results[i]       = DigitResult.Misplaced;
                        secretMatched[j] = true;
                        break;
                    }
                }
            }

            // Apply to slots
            for (int i = 0; i < length; i++)
                _slots[i].SetDisplay(guessDigits[i], results[i]);
        }

        // ── Shared ───────────────────────────────────────────────────────

        /// <summary>Clears existing slots and spawns fresh ones.</summary>
        private void SpawnSlots(int count)
        {
            // Fallback: load from Resources if Inspector reference is lost
            if (_digitSlotPrefab == null)
                _digitSlotPrefab = Resources.Load<GameObject>("Prefabs/DigitSlot");

            foreach (var slot in _slots)
                Destroy(slot.gameObject);
            _slots.Clear();

            Transform parent = _slotsContainer != null
                ? (Transform)_slotsContainer
                : transform;

            for (int i = 0; i < count; i++)
            {
                var go   = Instantiate(_digitSlotPrefab, parent);
                var slot = go.GetComponent<DigitSlot>();
                _slots.Add(slot);
            }
        }
    }
}