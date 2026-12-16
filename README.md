# Unity 2D Slot Machine Game


A playable 3-reel 2D slot machine game built with **Unity 6 (`6000.6.10f1`)**, **C#**, and **WebGL** for the **Underpin Services** Game Development Internship Assignment.

<div align="center">

# Unity Slot Machine Game

<img src="Screenshots/slot-machine-preview.webp" alt="Unity Slot Machine Game Preview" width="700">

**A 2D slot machine game developed using Unity and C#.**

</div>

---
---

## Game Overview & Features

- **3-Reel Vertical Slot Machine:** Three independent reels (`Reel_0`, `Reel_1`, `Reel_2`) framed inside a classic slot machine cabinet.
- **Smooth Reel Spinning & Staggered Stopping:** Reels scroll continuously downward with seamless off-screen wrapping inside `RectMask2D` viewports, then stop sequentially left-to-right (`1.1s`, `1.55s`, `2.0s`) using an `EaseOutCubic` deceleration curve.
- **Fair Random Number Generation (RNG):** Outcomes and scrolling symbols are selected dynamically using `UnityEngine.Random.Range`.
- **Win Detection & Payout System:** Matching all three symbols on the center payline awards `Bet × Symbol Multiplier` and updates the player's balance and win readout.
- **Interactive Lever & HUD:** Controls lock during spins, the cabinet lever pulls down (`slot-machine2` → `slot-machine3`) while spinning, and bet buttons automatically disable at minimum/maximum limits or when balance is insufficient.

---

## Controls & Gameplay Rules

- **SPIN (`SpinButton`):** Deducts the active bet and spins all three reels. Disabled while spinning or if `Balance < Bet`.
- **Decrease Bet (`◀`) / Increase Bet (`▶`):** Steps through available bet amounts: **`10`**, **`25`**, **`50`** *(default)*, **`100`**.
- **Starting Balance:** **`1000`**
- **Winning Condition:** All 3 center-row symbols (`Symbol_1` position at `Y = 0`) match after the reels settle.

### Symbol Payout Multipliers

| Symbol | Asset | Payout Multiplier |
| :--- | :--- | :---: |
| **Seven** | `slot-symbol1.png` | **10x** |
| **BAR** | `slot-symbol4.png` | **5x** |
| **Bell** | `slot-symbol3.png` | **3x** |
| **Cherry** | `slot-symbol2.png` | **2x** |

---

## Unity Version & Technologies Used

- **Engine:** Unity `6000.6.10f1` (2D Universal Render Pipeline)
- **Language:** C#
- **UI & Text:** Unity UI (`uGUI`), `RectMask2D`, `TextMeshPro`
- **Target Platform:** WebGL (`Build/WebGL/`)

---

## Script Responsibilities & Project Structure

All gameplay scripts live in `Assets/Scripts/` under the `SlotMachine` namespace, separated by responsibility:

| Script | Responsibility |
| :--- | :--- |
| `SymbolData.cs` | `[System.Serializable]` data model storing `symbolName`, `sprite`, and `payoutMultiplier`. |
| `ReelController.cs` | Attached to each reel (`Reel_0`, `Reel_1`, `Reel_2`). Controls vertical scrolling, seamless wrapping, RNG outcome selection, and `EaseOutCubic` settling onto `Y = 0`. |
| `SlotUIManager.cs` | Updates `BalanceText`, `BetText`, `WinText`, button interactability, and the lever's up/down sprites. |
| `SlotMachineManager.cs` | Coordinates the game loop, economy (`balance`, `betOptions`), staggered reel coroutines, win detection, and payout calculation. |

### Folder Structure

```text
SlotMachineGame/
├── Assets/
│   ├── Animations/
│   ├── Prefabs/
│   ├── Scenes/
│   │   └── MainScene.unity
│   ├── Scripts/
│   │   ├── ReelController.cs
│   │   ├── SlotMachineManager.cs
│   │   ├── SlotUIManager.cs
│   │   └── SymbolData.cs
│   ├── Settings/
│   ├── Sounds/
│   ├── TextMesh Pro/
│   └── UI/
│       ├── Background/
│       ├── Buttons/
│       ├── Machine/
│       ├── Panels/
│       └── Symbols/
├── Build/
│   └── WebGL/
│       ├── index.html
│       ├── Build/
│       └── TemplateData/
├── Packages/
├── ProjectSettings/
└── README.md
```

---

## How to Open and Run the Unity Project

1. Clone or download this repository.
2. Open **Unity Hub** and click **Add → Add project from disk**, then select the `SlotMachineGame` folder (Unity **`6000.6.10f1`**).
3. Open `Assets/Scenes/MainScene.unity`.
4. Press **Play (`▶`)** in the Unity Editor.

---

## How to Run the WebGL Build Locally

The WebGL build is located in **`Build/WebGL/`**. Because browsers block WebGL files when opened directly via `file://`, serve the folder over a local HTTP server:

```powershell
cd Build/WebGL
python -m http.server 8000
```

Then open **`http://localhost:8000`** in your browser.

---

## Design Decisions & Thought Process

1. **Layered Cabinet Rendering:** Layered `slot-machine5` (reel backdrop) → 3 `RectMask2D` reel viewports → `slot-machine4` (cabinet frame with transparent reel cutouts) → `slot-machine2`/`3` (lever) so spinning symbols stay cleanly framed inside the machine.
2. **Seamless 3-Slot Reel Loop:** Each reel holds 3 `90 × 90` symbol images spaced `105 px` apart inside a `108 × 210` `RectMask2D`. Symbols wrap off-screen at `Y = -157.5` (`+315 px`), and a monotonic `EaseOutCubic` settle brings the RNG-selected symbol cleanly to `Y = 0` without reverse-wrap artifacts.
3. **Clean OOP Separation:** Keeping data (`SymbolData`), animation (`ReelController`), presentation (`SlotUIManager`), and game rules (`SlotMachineManager`) separate makes the codebase easy to read, test, and extend.
