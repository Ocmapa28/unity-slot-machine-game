using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>
    /// Controls vertical scrolling, seamless wrapping, RNG selection, and smooth stopping
    /// for a single 3-slot reel inside a RectMask2D viewport.
    /// </summary>
    public class ReelController : MonoBehaviour
    {
        private const float SymbolSpacing = 105f;
        private const float WrapThresholdY = -157.5f;
        private const float LoopHeight = SymbolSpacing * 3f; // 315 px

        [Header("Reel Slot References (Top, Center, Bottom)")]
        [SerializeField] private Image[] symbolSlots = new Image[3];

        [Header("Spin Animation Settings")]
        [SerializeField] private float spinSpeed = 1400f;
        [SerializeField] private float settleDuration = 0.28f;

        /// <summary>Index of the symbol currently aligned on the center payline.</summary>
        public int CurrentCenterSymbolIndex { get; private set; }

        /// <summary>True while this reel is actively spinning or settling.</summary>
        public bool IsSpinning { get; private set; }

        private void Awake()
        {
            if (HasValidSlots())
            {
                return;
            }

            symbolSlots = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                Transform child = transform.Find($"Symbol_{i}");
                if (child != null)
                {
                    symbolSlots[i] = child.GetComponent<Image>();
                }
            }
        }

        /// <summary>
        /// Spins the reel for <paramref name="spinDuration"/> seconds, picks a random outcome,
        /// and smoothly settles the chosen symbol onto the center payline (Y = 0).
        /// </summary>
        public IEnumerator SpinRoutine(SymbolData[] symbols, float spinDuration)
        {
            if (symbols == null || symbols.Length == 0 || !HasValidSlots())
            {
                yield break;
            }

            IsSpinning = true;

            // Phase 1: Continuous downward scrolling with seamless off-screen wrapping.
            float elapsed = 0f;
            while (elapsed < spinDuration)
            {
                float deltaY = spinSpeed * Time.deltaTime;
                MoveAllSlotsDown(deltaY, symbols, randomizeOnWrap: true);
                elapsed += Time.deltaTime;
                yield return null;
            }

            // Phase 2: Pick a fair RNG outcome and assign it to the top slot entering from above.
            CurrentCenterSymbolIndex = Random.Range(0, symbols.Length);

            int topIndex = GetHighestSlotIndex();
            int midIndex = GetMiddleSlotIndex(topIndex);
            int botIndex = 3 - topIndex - midIndex;

            if (symbols[CurrentCenterSymbolIndex] != null)
            {
                symbolSlots[topIndex].sprite = symbols[CurrentCenterSymbolIndex].sprite;
            }

            // Top slot is guaranteed in [52.5, 157.5); dropping by startTopY brings it cleanly to Y = 0.
            float totalDrop = symbolSlots[topIndex].rectTransform.anchoredPosition.y;
            float settleElapsed = 0f;
            float previousOffset = 0f;

            while (settleElapsed < settleDuration)
            {
                settleElapsed += Time.deltaTime;
                float t = Mathf.Clamp01(settleElapsed / settleDuration);
                float easedT = EaseOutCubic(t);
                float currentOffset = totalDrop * easedT;
                float step = currentOffset - previousOffset;
                previousOffset = currentOffset;

                MoveAllSlotsDown(step, symbols, randomizeOnWrap: false);
                yield return null;
            }

            // Lock exact positions (+105, 0, -105) to eliminate floating-point drift.
            SetSlotY(botIndex, SymbolSpacing);
            SetSlotY(topIndex, 0f);
            SetSlotY(midIndex, -SymbolSpacing);

            IsSpinning = false;
        }

        private bool HasValidSlots()
        {
            if (symbolSlots == null || symbolSlots.Length < 3)
            {
                return false;
            }

            for (int i = 0; i < 3; i++)
            {
                if (symbolSlots[i] == null)
                {
                    return false;
                }
            }

            return true;
        }

        private void MoveAllSlotsDown(float deltaY, SymbolData[] symbols, bool randomizeOnWrap)
        {
            for (int i = 0; i < 3; i++)
            {
                RectTransform rt = symbolSlots[i].rectTransform;
                Vector2 pos = rt.anchoredPosition;
                pos.y -= deltaY;

                while (pos.y < WrapThresholdY)
                {
                    pos.y += LoopHeight;
                    if (randomizeOnWrap)
                    {
                        SymbolData randomSymbol = symbols[Random.Range(0, symbols.Length)];
                        if (randomSymbol != null)
                        {
                            symbolSlots[i].sprite = randomSymbol.sprite;
                        }
                    }
                }

                rt.anchoredPosition = pos;
            }
        }

        private int GetHighestSlotIndex()
        {
            int best = 0;
            float bestY = symbolSlots[0].rectTransform.anchoredPosition.y;
            for (int i = 1; i < 3; i++)
            {
                float y = symbolSlots[i].rectTransform.anchoredPosition.y;
                if (y > bestY)
                {
                    bestY = y;
                    best = i;
                }
            }
            return best;
        }

        private int GetMiddleSlotIndex(int highestIndex)
        {
            int a = (highestIndex + 1) % 3;
            int b = (highestIndex + 2) % 3;
            return symbolSlots[a].rectTransform.anchoredPosition.y >= symbolSlots[b].rectTransform.anchoredPosition.y
                ? a
                : b;
        }

        private void SetSlotY(int index, float y)
        {
            Vector2 pos = symbolSlots[index].rectTransform.anchoredPosition;
            pos.y = y;
            symbolSlots[index].rectTransform.anchoredPosition = pos;
        }

        private static float EaseOutCubic(float t)
        {
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }
    }
}