# Bug List and Known Issues (v0.7.0, CA3)

Device for every repro: Samsung Galaxy A15 (SM-A155F), Android 14, unless stated.
Owner for every item: Sean O'Leary (solo project).

**Severity scale**

| Severity | Meaning |
|---|---|
| **Critical** | Crash, soft lock, lost save, or a build that does not compile or install |
| **High** | Blocks part of the game or breaks a CA3 guardrail (frame time, lifecycle, rotation) |
| **Medium** | Noticeable to players but does not block play |
| **Low** | Cosmetic or content |

**Status:** **Fixed** (with commit), **Fixed – verify** (fixed in code, still to be confirmed on the device), **Open** (known issue, with a workaround where there is one).

---

## Summary

| ID | Title | Severity | Status | Found | Fixed in |
|---|---|---|---|---|---|
| BUG-01 | One-second hitch from runtime font loading | High | Fixed | 9 Nov (profiler) | `f1b07d9` |
| BUG-02 | Build broken: `Wallet.Instance` removed | Critical | Fixed | 11 Nov | `eaf9e9a` |
| BUG-03 | Info button disappears on the main menu | High | Fixed | CA2 | CA2 main menu |
| BUG-04 | Game rotates into landscape | High | Fixed – verify | 5 Dec (CA3 review) | `cf2c286` |
| GAP-01 | Three levels on one board layout | Low | Open (reduced) | Scope | 3 levels added |
| GAP-02 | No audio | Low | Open | Scope | |
| GAP-03 | No tutorial or onboarding | Medium | Open | Scope | |

---

## Bugs

### BUG-01: One-second hitch from runtime font loading
- **Severity:** High (a 938 ms freeze in play)
- **Repro:** Development build v0.3.0. Start a battle with the Profiler attached and play for about a minute. Frame 762 of the 9 Nov capture took 938.3 ms.
- **Cause:** TextMesh Pro was reading the font file on the main thread during play (`FontEngine.LoadFontFace_From_File` 61.9 ms, `File.Read` 58.8 ms, `FontEngine.Get_GPOS_Lookups` 53.1 ms). `GetFontFeaturesAtRuntime` was on, and `LiberationSans SDF` had a dynamic fallback.
- **Resolution:** Turned off `GetFontFeaturesAtRuntime`, removed the dynamic fallback (the static atlas covers all the ASCII text in the game), and buffered telemetry file writes (`f1b07d9`, 14 Nov).
- **Evidence:** The worst frame went from 938.3 ms to 64 ms (−93%) in a Profile Analyzer comparison on the same device (`docs/CA2/baseline/thermal-soak/before.data`, `after.data`). See `docs/CA2/Performance_Baseline.md`.
- **Side effect:** A character outside the atlas now shows □ instead of loading a font. That's acceptable while all game text is ASCII.

### BUG-02: Build broken: `Wallet.Instance` removed
- **Severity:** Critical (the project did not compile)
- **Repro:** Open the project at the 11 Nov working copy. Compile errors appear in `WalletHud`, `TurnManager`, `WalletPersistence` and `CoinShop`.
- **Cause:** An uncommitted edit removed the `Wallet.Instance` singleton, which four scripts use.
- **Resolution:** Restored the singleton (`eaf9e9a`, 11 Nov), before the showcase.
- **Lesson:** Commit working states more often, and compile before every build.

### BUG-03: Info button disappears on the main menu
- **Severity:** High (the About / Build Info screen could not be opened)
- **Repro:** CA2 build. Launch the game; the Info button vanishes as soon as the main menu appears.
- **Cause:** A second `Info` component had been added to the button itself. Its `Awake()` hid its `panel`, which was the button.
- **Resolution:** Removed the duplicate component, so there's one `Info` on the menu with the panel set correctly.

### BUG-04: Game rotates into landscape
- **Severity:** High (fails the rotation scenario; the portrait board and UI aren't laid out for landscape)
- **Repro:** v0.6.0. Turn auto-rotate on and turn the phone sideways in the menu or a battle. The game rotates. The APK manifest has `screenOrientation=13` (fullUser).
- **Cause:** Player Settings → Default Orientation was **Auto Rotation** with all four orientations allowed, while the README said it was locked to portrait.
- **Resolution:** Set Default Orientation to **Portrait**, and added `Screen.orientation = ScreenOrientation.Portrait` in `MobileBootstrap.Awake()` (`cf2c286`, 5 Dec).
- **Verify:** `aapt2 dump xmltree --file AndroidManifest.xml <apk> | grep screenOrientation` should show `=1`. Then turn auto-rotate off and run `adb shell settings put system user_rotation 1`; the game should stay in portrait.

---

## Known gaps

### GAP-01: Three levels on one board layout
- **Severity:** Low (content)
- **Was:** a single battle, so a win led nowhere (raised in the player survey: "No progression after a win").
- **Now:** three levels (`Levels.cs`): Skirmish (3 enemies), Flanked (4 enemies, +1 HP) and Last Stand (5 enemies, +1 HP, +1 ATK). A win unlocks **Next level**, and progress is saved.
- **Still open:** every level uses the same open 6×8 board, with no terrain or obstacles, and one enemy type.

### GAP-02: No audio
- **Severity:** Low (polish). Hits give haptic feedback instead (it can be turned off in Settings).

### GAP-03: No tutorial or onboarding
- **Severity:** Medium. The controls are explained only in the README. The colour code (yellow = selected, blue = move, red = attack) has to be learned by trial.
