# 3-day-project-2
# Big Boy Alan

A turn-based C# console fighting game where you square off against a 7-foot-tall, 5-year-old named Alan after a heated debate over phonk music.

## Gameplay & Mechanics

Both you and Alan start with **10 HP**. Each turn, you pick one of three moves while Alan randomly selects his:

* **1. Jab** — Beats nothing directly, trades damage with Uppercut, and loses to Block.
* **2. Block** — Counters Jab (dealing 1 damage to Alan), but gets broken by Uppercut.
* **3. Uppercut** — Smashes through Block (dealing 1 damage to Alan), but trades damage with Jab.

| Your Move | Alan: Jab | Alan: Block | Alan: Uppercut |
| :--- | :--- | :--- | :--- |
| **Jab** | Tie (0 dmg) | You take 1 dmg | Both take 1 dmg |
| **Block** | Alan takes 1 dmg | Tie (0 dmg) | You take 1 dmg |
| **Uppercut** | Both take 1 dmg | Alan takes 1 dmg | Tie (0 dmg) |

*(Note: There are also a couple of hidden Easter eggs built into the name prompt and combat menu.)*

## How to Run

1. Make sure you have the [.NET SDK](https://dotnet.microsoft.com/download) installed.
2. Clone or download the project folder.
3. Open a terminal in the project directory and run:
   ```bash
   dotnet run