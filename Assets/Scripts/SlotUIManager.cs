using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>
    /// Updates HUD text fields, button interactability, and the machine lever visual state.
    /// </summary>
    public class SlotUIManager : MonoBehaviour
    {
        [Header("HUD Text References")]
        [SerializeField] private TMP_Text balanceText;
        [SerializeField] private TMP_Text betText;
        [SerializeField] private TMP_Text winText;

        [Header("Button References")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button betDecreaseButton;
        [SerializeField] private Button betIncreaseButton;

        [Header("Lever Visuals")]
        [SerializeField] private Image leverImage;
        [SerializeField] private Sprite leverUpSprite;
        [SerializeField] private Sprite leverDownSprite;

        /// <summary>Updates the displayed player balance.</summary>
        public void UpdateBalance(int balance)
        {
            if (balanceText != null)
            {
                balanceText.text = balance.ToString();
            }
        }

        /// <summary>Updates the displayed bet amount and arrow button states.</summary>
        public void UpdateBet(int bet, bool canDecrease, bool canIncrease)
        {
            if (betText != null)
            {
                betText.text = bet.ToString();
            }

            if (betDecreaseButton != null)
            {
                betDecreaseButton.interactable = canDecrease;
            }

            if (betIncreaseButton != null)
            {
                betIncreaseButton.interactable = canIncrease;
            }
        }

        /// <summary>Displays the payout amount when a spin wins, or clears it on loss.</summary>
        public void ShowWin(int payout)
        {
            if (winText == null)
            {
                return;
            }

            winText.text = payout > 0 ? $"+{payout}" : "0";
        }

        /// <summary>
        /// Locks/unlocks controls and flips the lever sprite during a spin.
        /// </summary>
        public void SetSpinningState(bool isSpinning, bool canSpin, bool canDecreaseBet, bool canIncreaseBet)
        {
            if (spinButton != null)
            {
                spinButton.interactable = !isSpinning && canSpin;
            }

            if (betDecreaseButton != null)
            {
                betDecreaseButton.interactable = !isSpinning && canDecreaseBet;
            }

            if (betIncreaseButton != null)
            {
                betIncreaseButton.interactable = !isSpinning && canIncreaseBet;
            }

            if (leverImage != null)
            {
                Sprite target = isSpinning ? leverDownSprite : leverUpSprite;
                if (target != null)
                {
                    leverImage.sprite = target;
                }
            }
        }
    }
}