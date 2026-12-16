using System.Collections;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Coordinates the slot machine game loop: balance, betting, staggered reel spins,
    /// win detection, and payout calculation.
    /// </summary>
    public class SlotMachineManager : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private ReelController[] reels = new ReelController[3];
        [SerializeField] private SlotUIManager uiManager;

        [Header("Symbols & Payouts")]
        [SerializeField] private SymbolData[] symbols;

        [Header("Economy Settings")]
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int[] betOptions = { 10, 25, 50, 100 };
        [SerializeField] private int defaultBetIndex = 2; // 50

        [Header("Spin Timing")]
        [SerializeField] private float baseSpinDuration = 1.1f;
        [SerializeField] private float reelStopDelay = 0.45f;

        private int balance;
        private int currentBetIndex;
        private bool isSpinning;

        private int CurrentBet => betOptions != null && betOptions.Length > 0
            ? betOptions[Mathf.Clamp(currentBetIndex, 0, betOptions.Length - 1)]
            : 0;

        private bool CanDecreaseBet => currentBetIndex > 0;
        private bool CanIncreaseBet => betOptions != null && currentBetIndex < betOptions.Length - 1;
        private bool CanSpin => !isSpinning && CurrentBet > 0 && balance >= CurrentBet;

        private void Start()
        {
            balance = startingBalance;
            currentBetIndex = betOptions != null && betOptions.Length > 0
                ? Mathf.Clamp(defaultBetIndex, 0, betOptions.Length - 1)
                : 0;

            if (uiManager != null)
            {
                uiManager.ShowWin(0);
            }

            RefreshUI();
        }

        /// <summary>Starts a spin if the player is not already spinning and has enough balance.</summary>
        public void Spin()
        {
            if (!CanSpin || !HasValidSetup())
            {
                return;
            }

            StartCoroutine(SpinSequenceRoutine());
        }

        /// <summary>Increases the active bet to the next option (connected to BetIncreaseButton).</summary>
        public void IncreaseBet()
        {
            if (isSpinning || !CanIncreaseBet)
            {
                return;
            }

            currentBetIndex++;
            RefreshUI();
        }

        /// <summary>Decreases the active bet to the previous option (connected to BetDecreaseButton).</summary>
        public void DecreaseBet()
        {
            if (isSpinning || !CanDecreaseBet)
            {
                return;
            }

            currentBetIndex--;
            RefreshUI();
        }

        private IEnumerator SpinSequenceRoutine()
        {
            isSpinning = true;
            int activeBet = CurrentBet;
            balance -= activeBet;

            if (uiManager != null)
            {
                uiManager.ShowWin(0);
                uiManager.UpdateBalance(balance);
                uiManager.SetSpinningState(true, false, false, false);
            }

            // Start all three reels simultaneously with staggered stop durations.
            for (int i = 0; i < reels.Length; i++)
            {
                float duration = baseSpinDuration + (i * reelStopDelay);
                StartCoroutine(reels[i].SpinRoutine(symbols, duration));
            }

            // Wait until every reel finishes its settle animation.
            while (AnyReelSpinning())
            {
                yield return null;
            }

            EvaluateWin(activeBet);

            isSpinning = false;
            RefreshUI();
        }

        private void EvaluateWin(int activeBet)
        {
            int first = reels[0].CurrentCenterSymbolIndex;
            int second = reels[1].CurrentCenterSymbolIndex;
            int third = reels[2].CurrentCenterSymbolIndex;

            bool isWin = (first == second) && (second == third);
            if (isWin && first >= 0 && first < symbols.Length && symbols[first] != null)
            {
                int payout = activeBet * symbols[first].payoutMultiplier;
                balance += payout;

                if (uiManager != null)
                {
                    uiManager.ShowWin(payout);
                    uiManager.UpdateBalance(balance);
                }

                Debug.Log($"WIN! 3x {symbols[first].symbolName} | Payout: {payout} | Balance: {balance}");
            }
            else if (uiManager != null)
            {
                uiManager.ShowWin(0);
            }
        }

        private bool AnyReelSpinning()
        {
            for (int i = 0; i < reels.Length; i++)
            {
                if (reels[i] != null && reels[i].IsSpinning)
                {
                    return true;
                }
            }
            return false;
        }

        private bool HasValidSetup()
        {
            if (symbols == null || symbols.Length == 0 || reels == null || reels.Length < 3)
            {
                Debug.LogWarning("SlotMachineManager: Missing reels or symbols in Inspector.");
                return false;
            }

            for (int i = 0; i < 3; i++)
            {
                if (reels[i] == null)
                {
                    Debug.LogWarning($"SlotMachineManager: Reel_{i} is not assigned.");
                    return false;
                }
            }

            return true;
        }

        private void RefreshUI()
        {
            if (uiManager == null)
            {
                return;
            }

            uiManager.UpdateBalance(balance);
            uiManager.UpdateBet(CurrentBet, CanDecreaseBet, CanIncreaseBet);
            uiManager.SetSpinningState(false, CanSpin, CanDecreaseBet, CanIncreaseBet);
        }
    }
}