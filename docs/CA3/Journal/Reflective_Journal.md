# Reflective Development Journal: CA3 Final Prototype

**Project:** Turn Based Tactics (micro turn-based tactics, Android)
**Final build:** v0.7.0, versionCode 7, build ID `e8dc2938` (`Builds/Final/TurnBasedTactics.apk`)
**Device:** Samsung Galaxy A15 (SM-A155F), Helio G99, Android 14, Vulkan, 90 Hz
**Engine:** Unity 6.6 (6000.6.0f1), URP 2D, IL2CPP, ARM64
**Author:** Sean O'Leary · **Date:** 6 December 2026

---

## 1. Timeline of decisions

| When | Decision | Why |
|---|---|---|
| 14–16 Sep | Touch input, then pause and lifecycle handling (`0138cab`) before any gameplay | Building `LifecycleGuard` first meant later systems (the enemy turn, input) could rely on `Time.timeScale` and one `IsPaused` flag from the start. |
| 24–29 Sep | Text scaling (S/M/L), `FrameTimeSampler` and `RenderScaleProbe` | Accessibility and measurement before content. `FrameTimeSampler` turned out to be the most useful tool in the project. |
| 2 Oct | Release pipeline: signed keystore outside the repo, versionCode discipline (`3e533b8`) | So that every build I shared could install over the last one. I still broke this rule twice (see section 5). |
| 8 Oct – 5 Nov | **Scope cut:** one 6×8 board, one unit type, one enemy AI (`4edcef4`) | A fuller tactics game (terrain, classes, abilities) wasn't realistic alongside other modules. I chose a complete loop over a wide one. |
| 9–11 Nov | Economy: coins per kill, +1 ATK upgrades; `coinsPerKill` 10 → 40 (`3c99052`) | At 10 coins, the first upgrade took four wins. At 40, it arrives after the first win, inside the attention span of a test session. |
| 14 Nov | Font hitch fix (`f1b07d9`) | The biggest measured problem in CA2 (section 3). |
| 16 Nov | Adaptive Performance and an on-screen thermal overlay | Visibility first; automatic scaling was deferred (section 5). |
| 24 Nov | Feedback form linked from the main menu (`41f1439`) | Putting the survey inside the game removes a step for testers. |
| 5 Dec | Portrait lock (`cf2c286`), new board and unit art (`4b62363`) | A rotation bug found while reviewing against the brief, and testers' comments about the HP labels. |
| 6 Dec | **Pivot:** three levels driven by data (`fd31f4c`) instead of new scenes | Survey: "No progression after a win". One `Levels.cs` table reused the scene, prefabs and UI, so the change touched two scripts. |
| 6 Dec | Final build `e8dc2938`, QA run, performance measurements | Evidence for the final build, not an earlier one. |

**Risks addressed:** lifecycle (built first, tested in T1a–T1c), install failures (keystore and versionCode), main-thread stalls (font fix) and orientation (manifest lock, T2). **Risks accepted:** no audio, no tutorial, and the frame-pacing issue described below.

---

## 2. Technical deep-dive: lifecycle resilience on a turn-based game

Mobile games are interrupted constantly: Home, calls, the notification shade, permission dialogs. A turn-based game has a specific risk here. The enemy turn is a coroutine that moves units on timers, so if it keeps running while the player is away, they come back to a board that has changed without them.

`LifecycleGuard` handles two Unity callbacks:

- `OnApplicationPause(true)` fires on Home, app switch, an incoming call and screen-off. It calls `PlayerPrefs.Save()` and then pauses.
- `OnApplicationFocus(false)` fires when the app stays visible but loses focus: the notification shade, a dialog, the keyboard.

Pausing sets `Time.timeScale = 0` and raises a `PausedChanged` event that `PauseMenu` listens to. The key design choice was in `TurnManager`: the enemy turn waits with `WaitForSeconds`, which uses **scaled** time, so a pause freezes the enemy mid-turn rather than letting it finish in the background. Tap input checks `LifecycleGuard.IsPaused` and ignores taps while paused. Resuming is always the player's choice: `OnApplicationPause(false)` deliberately does nothing, so the game never resumes behind the pause panel.

I checked this on the final build with adb rather than by hand. Ten scripted Home-and-return cycles (`input keyevent KEYCODE_HOME` followed by a launcher intent) produced ten activity starts in logcat, all in the **same process (PID 17900)**, with no second `session_start`, no FATAL and no ANR. The pause panel was showing on every return, and **Resume** continued the same turn (T1a). The notification shade (T1b) and a full-screen timer standing in for a call (T1c) gave the same result.

**Self-critique:** the save happens on pause, and the wallet also saves on every change, but I didn't get to the force-stop test that would prove the save survives the process being killed. I'm confident in the code path, but I don't have evidence for it, and those are different things.

---

## 3. Technical deep-dive: frame time and frame pacing

### The one-second freeze (CA2, carried into CA3)

The 9 Nov profiler capture had one frame of **938.3 ms**. My first assumption was a dynamic font atlas generating glyphs, but the atlas was already static. The markers said otherwise: `FontEngine.LoadFontFace_From_File` (61.9 ms), `File.Read` (58.8 ms) and `FontEngine.Get_GPOS_Lookups` (53.1 ms). TextMesh Pro was opening the font file on the main thread during play because `GetFontFeaturesAtRuntime` was on and `LiberationSans SDF` had a dynamic fallback. I turned both off and buffered telemetry writes, which had also been doing file I/O on gameplay frames. The worst frame fell to **64 ms (−93%)** in a Profile Analyzer comparison on the same device.

The trade-off is that a character outside the atlas now renders as □. That's visible rather than hidden, which I prefer, but it constrained the UI: the level banner uses a hyphen instead of a middle dot because the dot isn't in the atlas.

### Steady, but at the wrong rate

The bigger lesson came from the average. Across an 11-minute session on the final build, `FrameTimeSampler` logged 42 steady 600-frame windows with a median average of **22.40 ms**, never leaving 22.3–23.2 ms. That's very stable, but it's **45 fps**, not the 60 I target. The A15 panel runs at 90 Hz, so a refresh is 11.1 ms. 22.2 ms is exactly two refreshes. With `targetFrameRate = 60`, which doesn't divide 90, the game settles on every second refresh.

The p99 told the next part of the story. In CA2 it was 22.4 ms, nearly equal to the average. In CA3 it is **33.3 ms in 36 of 42 windows**: in most 10-second windows, at least 1% of frames wait for a third refresh. Something in the CA3 changes (the new sprites, the extra UI, or simply more varied play during testing) pushes some frames past 22.2 ms, and the pacing turns a small overrun into a full 11 ms step.

What I'd do next, in order: set the target to a divisor of the panel rate (45 or 90) or turn on Optimized Frame Pacing (Android Developers, n.d.a), then compare p99 using the same logcat method. I didn't change the pacing for this submission, because changing frame timing on the final day without time to measure it would trade a known, stable behaviour for an unknown one. The FAQ's advice to prefer stable frame times over peak FPS supports leaving it.

---

## 4. Performance story: measured, changed, before and after

| What | Before | After | Change |
|---|---|---|---|
| Worst frame | 938.3 ms (9 Nov) | 64 ms (15 Nov) | Font loading removed from gameplay |
| APK size | 58.8 MB (v0.1.0) | 33.4 MB (v0.7.0) | Mostly from v0.1.0 to v0.3.0 (33.1 MB); cause not isolated |
| Cold start (`am start -W`, median of 3) | 448 ms (`7236325c`) | 264 ms (`e8dc2938`) | Same method, same day; not attributable to a code change |
| p99 frame time | 22.4 ms (CA2) | 33.3 ms (CA3) | **Regression**, not yet fixed |

Other final-build readings: **187 MB PSS**, **99 B GC/frame** (CA2 capture; the turn manager reuses its lists), battery at 26.5 °C, Android thermal status 0, and Adaptive Performance showing NoWarning in every QA screenshot.

I'm least satisfied with the thermal side. Adaptive Performance is installed and the overlay shows its warning level, but nothing in the game reacts to it. The readings show the phone never got close to throttling, so the missing mitigation hasn't hurt players. But the brief asks for graceful degradation and I only built the measuring half. The plan is to subscribe to thermal events and drop the URP render scale to 0.75 at `ThrottlingImminent`, then to 30 fps at `Throttling`. The overlay itself also allocates a string every frame, which contradicts my own GC goal.

---

## 5. Self-critique

**Testing found a bug that players had already reported.** Two of three survey responses said selection was unreliable. Only during QA did a phone screenshot show the **Upgrade** button, the coin count and the thermal overlay drawn on top of board tiles. `TurnManager.IsOverUI()` deliberately ignores taps that land on UI, which is correct for buttons but means a covered tile can't be tapped. That's BUG-05. I found it on the deadline day and chose not to rebuild, so it ships open. The overlap is obvious in any phone screenshot; reviewing a device screenshot of every build would have caught it weeks earlier.

**I merged code before compiling it.** The three-level change was committed and pushed to `main` before Unity had compiled it. The final build compiled it without errors, but that was luck rather than process, and the full Next level → Last Stand → Play again flow still needs a play-through on the device. Small commits helped me recover from the `Wallet.Instance` build break in CA2; I didn't apply the same discipline here.

**versionCode slipped twice.** The showcase build (0.3.0) and the first 0.7.0 build both shipped with versionCode 2. The second time, `aapt2 dump badging` caught it before testing.

**The survey was too small.** Three responses, not ten. They still drove two shipped changes (three levels; HP number moved onto the token) and identified BUG-05, but three people can show a direction, not prove anything.

**Test coverage was narrower than planned.** I ran resume and background, rotation, memory and start-up on the final build. No network, battery saver and low-memory killing weren't run. I'd prioritise them next, because they're cheap to script with adb.

---

## 6. AI-assisted coding statement

I used **Claude (Anthropic)** through Claude Code throughout CA3 (Anthropic, 2026).

**What I used it for:**
- Assessing the project against the CA3 brief and its checklist, which set my priorities for the final week.
- Code: `Levels.cs` and the `TurnManager` changes for three levels; the import settings for new sprites; a Python (Pillow) script that generated the tile and unit-token sprites (Clark and contributors, n.d.).
- Documents: the README, the bug list, the QA test plan with adb commands, the performance page, the survey insights, the six slides, and a **first draft of this journal**, written from my commits, captures and test results. I reviewed and edited it.
- Running read-only adb measurements (memory, temperature, thermal status) and parsing my logcat into the frame-time statistics above.

**Where it helped:** turning raw output into evidence, such as splitting 46 frame-time windows into interrupted and steady, and spotting from a QA screenshot that the HUD overlapped the board.

**Where its output was wrong or needed correcting:**
- A logcat command in the generated test plan (`'*:S'` unquoted) failed in my shell, zsh. It was corrected and the plan updated.
- A draft slide claimed the rotation fix had been "checked with a forced rotation over adb". That test hadn't been run, so the claim was removed.
- The HP label font size in the new prefab was an estimate, not a measurement; I had to check it on the device.
- The level code was written and committed without being compiled. The final build compiled it, but play-testing the whole three-level flow is still my responsibility (section 5).
- It committed an editor swap file by accident, which was removed before pushing.

**What I'm accountable for:** I decided what to build and what to cut, built and installed every APK, ran every test on my phone and observed the results, and checked every figure in this journal against my captures. Results that weren't measured aren't reported.

---

## References

Android Developers (n.d.a) *Frame Pacing library*. Available at: https://developer.android.com/games/sdk/frame-pacing (Accessed: 6 December 2026).

Android Developers (n.d.b) *App startup time*. Available at: https://developer.android.com/topic/performance/vitals/launch-time (Accessed: 6 December 2026).

Android Developers (n.d.c) *Android Debug Bridge (adb)*. Available at: https://developer.android.com/tools/adb (Accessed: 6 December 2026).

Anthropic (2026) *Claude* [Large language model, via Claude Code]. Available at: https://claude.ai (Accessed: 6 December 2026).

Clark, J.A. and contributors (n.d.) *Pillow (PIL Fork)*. Available at: https://python-pillow.org (Accessed: 5 December 2026).

Unity Technologies (n.d.a) *Application.targetFrameRate*. Unity Scripting API. Available at: https://docs.unity3d.com/ScriptReference/Application-targetFrameRate.html (Accessed: 6 December 2026).

Unity Technologies (n.d.b) *MonoBehaviour.OnApplicationPause(bool)*. Unity Scripting API. Available at: https://docs.unity3d.com/ScriptReference/MonoBehaviour.OnApplicationPause.html (Accessed: 6 December 2026).

Unity Technologies (n.d.c) *The Profiler window*. Unity Manual. Available at: https://docs.unity3d.com/Manual/Profiler.html (Accessed: 6 December 2026).
