# Player Survey: Responses, Insights and Changes (CA3)

**Form:** Microsoft Forms, linked from the main menu (**Feedback Form**): https://forms.cloud.microsoft/e/S8tygMXT09
**Raw responses:** `docs/CA3/FeedbackForm.ods` (exported from Forms; anonymous; all three gave consent)
**Responses received:** **3** (23 Nov, 1 Dec, 5 Dec). **The brief asks for at least 10; only 3 responses arrived before the deadline.** With 3 responses the counts below show direction, not statistics. Where 2 of 3 testers agree, I treated it as a strong signal.

## 1. Fields collected

Device and Android version; build ID (from the Info screen); install result; minutes played; crash or freeze seen; **Feel** (1–5: smoothness, heat, battery, responsiveness); **Loop** (1–5: understood the goal, wanted one more go, fair difficulty); one thing to change; one thing to fix; consent.

## 2. Responses

| # | Date | Device | Build ID | Install | Minutes | Crash / freeze | Feel | Loop | Change | Fix |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 23 Nov | Samsung Galaxy A55 (SM-A556B), Android 14 | `968c03fe` | Worked first time | 5 | None | 4 | 3 | No progression after a win | Difficult to select players |
| 2 | 1 Dec | Samsung Galaxy A15 (SM-A155F), Android 14 | `17e1f6eb` | Worked first time | 5 | None | 4 | 3 | Main goal is slightly confusing | Tap input sometimes doesn't work |
| 3 | 5 Dec | Samsung Galaxy S25 FE | `17e1f6eb` | Worked first time | 7 | None | 4 | 4 | Make the HP UI smaller | Enemy HP UI doesn't move with enemy movement |

**Summary:** 3/3 installed first time · 0/3 crashes or freezes · Feel average **4.0** / 5 · Loop average **3.3** / 5 · 5.7 minutes played on average.
Build `17e1f6eb` is v0.6.0 (30 Nov); `968c03fe` is an earlier build (23 Nov). Both came before the CA3 changes below.

## 3. Insights and changes

| # | Insight | Evidence | Change made / decision | Status |
|---|---|---|---|---|
| I1 | **Tapping and selecting units is unreliable.** This was the most repeated problem. | 2 of 3 ("Difficult to select players", "Tap input sometimes doesn't work") | Investigated during QA. The HUD (Upgrade button, coin count, thermal overlay) sits on top of board tiles, and `TurnManager` ignores taps that land on UI, so covered tiles can't be tapped. Logged as **BUG-05** (High) with the fix planned: move the HUD into the empty bands above and below the board, and untick Raycast Target on labels. | Root cause found; **fix not shipped** in `e8dc2938` |
| I2 | **A win led nowhere, so there was no reason to keep playing.** | 1 of 3 ("No progression after a win"); Loop score 3.3 / 5 | **Added three levels** (`Levels.cs`: Skirmish, Flanked, Last Stand) with a **Next level** button after a win, saved progress, and coins and upgrades that carry over (`fd31f4c`). | **Done** in `e8dc2938` |
| I3 | **The HP number was too big and looked detached from enemies.** | 1 of 3 (both of response 3's comments) | The HP label sat 0.74 units below the unit, on the next tile, and most likely flipped to the tile above on enemies, which are rotated 180°. **Moved the HP number onto the unit token**, in smaller dark text (`4b62363`). | **Done** in `e8dc2938` |
| I4 | **The goal isn't clear at first.** | 1 of 3 ("Main goal is slightly confusing"); Loop 3.3 / 5 | Partly addressed: the banner now shows `Level 1/3 - Turn 1: your move`, and the result panel names the level and what's next. A tutorial or goal card is still missing (**GAP-03**). | Partly done |
| I5 | **It runs smoothly and doesn't overheat on three different phones.** | Feel 4 / 4 / 4; no crashes on a mid-range A15, a mid-range A55 and a high-end S25 FE | Confirms the CA2 priority of stable frame times. Kept the 60 fps cap and measured again for CA3 (performance page): steady 45 fps on the A15, no thermal warnings. No change needed. | Confirmed |
| I6 | **Sideloading works.** | 3 of 3 installed first time | Kept the release pipeline (release-signed, ARM64, versionCode raised for each build) and stated in the README how to install. | Confirmed |

## 4. What I'd do with more responses

- Re-test I1 after the HUD fix, with the same two questions, to see whether the tap complaints stop.
- Add a question asking which level the tester reached, now that there are three, to check the difficulty ramp (Last Stand: 5 enemies, +1 HP, +1 ATK).
