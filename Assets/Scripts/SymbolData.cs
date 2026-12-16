using UnityEngine;

namespace SlotMachine
{
    [System.Serializable]
    public class SymbolData
    {
        [Tooltip("Display name of the symbol.")]
        public string symbolName;

        [Tooltip("sprite rendered inside the reel slot.")]

        public Sprite sprite;

        [Tooltip("Payout multiplier when all three reels land on the sysmbol.")]
        [Min(1)]
        public int payoutMultiplier = 2;
    }
}