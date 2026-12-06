# QA Test Plan and Results (CA3)

**Game:** Turn Based Tactics  **Package:** `com.seanoleary.turnbasedtactics`
**Build under test:** final build v0.7.0, versionCode 7, build ID `e8dc2938`, built 6 Dec 15:53, release (not debuggable), ARM64 (`Builds/Final/TurnBasedTactics.apk`). Every result below is for this build unless a row says otherwise.
An earlier build (versionCode 2, build ID `7236325c`, without the new art and levels) was used for a first pass of T2 and T4; those results are kept as notes for comparison.
**Tester / owner:** Sean O'Leary  **Date run:** 6 Dec 2026, 15:42–16:10

A test is only marked Pass with the evidence file named in its row.

---

## 0. Setup

Connect the phone with USB debugging on, then run these from the project folder:

```bash
PKG=com.seanoleary.turnbasedtactics
ACT=com.unity3d.player.UnityPlayerGameActivity
EV=docs/CA3/QA/evidence
mkdir -p $EV

adb devices                                    # the phone must be listed as "device"
adb install -r Builds/Final/TurnBasedTactics.apk
adb shell getprop ro.product.model             # device model for the matrix
adb shell getprop ro.build.version.release     # Android version
```

In a **second terminal**, record logcat for the whole session. This file is the evidence for several tests:

```bash
adb logcat -c
mkdir -p docs/CA3/QA/evidence
adb logcat -v time Unity:I ActivityTaskManager:I ActivityManager:I '*:S' > docs/CA3/QA/evidence/logcat-testplan.txt
```

Screenshot helper:

```bash
shot() { adb exec-out screencap -p > "$EV/$1.png"; echo "saved $EV/$1.png"; }
```

---

## 1. Device matrix

| Phone | SoC / GPU | RAM | Android | Panel Hz | Tier | Owner | Builds tested |
|---|---|---|---|---|---|---|---|
| Samsung Galaxy A15 (SM-A155F) | MediaTek Helio G99 / Mali-G57 MC2 | 4 GB (3.7 GB visible) | 14 | 90 | Mid / low | Me (primary) | 0.2.0 to 0.7.0 (`e8dc2938`) |
| Samsung Galaxy A55 (SM-A556B) | Exynos 1480 | not reported | 14 | 120 | Mid | Survey tester 1 | `968c03fe` |
| Samsung Galaxy S25 FE | not reported | not reported | not reported | 120 | High | Survey tester 3 | `17e1f6eb` |

Rows 2 and 3 come from the player survey (`docs/CA3/FeedbackForm.ods`). Both testers reported that the build installed first time and that there were no crashes.

---

## 2. Test cases

### T1. Resume and background

**Pass when:** every interruption pauses the battle and shows the pause panel; **Resume** continues the same turn; no soft lock, black screen or crash.

```bash
# T1a: 10 Home and return cycles in the middle of a battle
for i in $(seq 1 10); do
  adb shell input keyevent KEYCODE_HOME; sleep 2
  adb shell monkey -p $PKG -c android.intent.category.LAUNCHER 1 >/dev/null; sleep 3
done
shot T1a-after-10-cycles

# T1b: notification shade (focus loss without leaving the app)
adb shell cmd notification post -S bigtext -t "QA" qa1 "Test notification"
adb shell cmd statusbar expand-notifications; sleep 2; shot T1b-shade
adb shell cmd statusbar collapse; sleep 1; shot T1b-after

# T1c: an interruption that takes over the screen (a 5-second timer, standing in for a call)
adb shell am start -a android.intent.action.SET_TIMER \
  --ei android.intent.extra.alarm.LENGTH 5 --ez android.intent.extra.alarm.SKIP_UI true
# wait for the timer to ring, dismiss it, return to the game
shot T1c-after-timer
```

| ID | Step | Expected | Result | Evidence |
|---|---|---|---|---|
| T1a | 10 × Home, then return | Pause panel each time, Resume works, same turn | ☑ **Pass**: pause panel on every return; Resume continued the same turn with units in place | `T1a-after-10-cycles.png`; logcat: 10 launcher `START`s 15:59:15–16:00:04, same process (PID 17900) throughout, no second `session_start`, no FATAL/ANR |
| T1b | Notification shade | Battle pauses while the shade is open | ☑ **Pass**: pause panel shown after the shade closed; still Level 1, Turn 1 | `T1b-shade.png` (personal notifications blurred), `T1b-after.png` (6 Dec 16:05) |
| T1c | Timer takes over the screen (in place of a call) | Paused on return, same state, no crash | ☑ **Pass**: pause panel shown on return; same board, Level 1, Turn 1 | `T1c-after-timer.png` (16:07); logcat: clock `SET_TIMER` activity started 16:07:32, game process (PID 17900) never died |

### T2. Rotation lock

**Pass when:** the build's manifest locks the activity to portrait.

```bash
~/Android/Sdk/build-tools/36.0.0/aapt2 dump xmltree --file AndroidManifest.xml \
  Builds/Final/TurnBasedTactics.apk | grep screenOrientation   # expect =1
```

| ID | Step | Expected | Result | Evidence |
|---|---|---|---|---|
| T2 | Manifest check | `screenOrientation=1` | ☑ **Pass**: `screenOrientation=1`, `versionCode='7'` | command output (6 Dec; the earlier `7236325c` build also passed) |

### T3. Memory footprint

**Pass when:** the footprint is recorded during a battle.

```bash
adb shell dumpsys meminfo $PKG | grep -E "TOTAL PSS|TOTAL RSS|Native Heap|Java Heap|Graphics"
```

| ID | Step | Expected | Result | Evidence |
|---|---|---|---|---|
| T3 | `dumpsys meminfo` during a battle | Recorded | ☑ **Recorded**: TOTAL PSS 191,054 KB (about 187 MB), TOTAL RSS 121,836 KB, at 16:10 | command output; see `performance.md` |

### T4. Cold and warm start

**Pass when:** the times are recorded; cold start is under 5 s and warm start under 1 s on the A15.

```bash
# Cold start: 3 runs, take the median
for i in 1 2 3; do
  adb shell am force-stop $PKG; sleep 2
  adb shell am start -W -n $PKG/$ACT | grep -E "TotalTime|WaitTime"
done | tee $EV/T4-cold.txt

# Warm start: 3 runs (the app stays in memory)
for i in 1 2 3; do
  adb shell input keyevent KEYCODE_HOME; sleep 2
  adb shell am start -W -n $PKG/$ACT | grep -E "TotalTime|WaitTime"
done | tee $EV/T4-warm.txt
```

| ID | Measure | Run 1 | Run 2 | Run 3 | Median | Result | Evidence |
|---|---|---|---|---|---|---|---|
| T4a | Cold start TotalTime (ms) | 401 | 259 | 264 | **264** | ☑ **Pass** (< 5 s) | `T4-cold.txt` (`e8dc2938`, 6 Dec) |
| T4b | Warm start TotalTime (ms) | 70 | 110 | 87 | **87** | ☑ **Pass** (< 1 s) | `T4-warm.txt` (`e8dc2938`, 6 Dec) |
| (earlier build) | `7236325c`, cold / warm runs | 676 / 130 | 304 / 78 | 448 / 115 | 448 / 115 | Pass | first pass, 6 Dec |

For comparison, the CA1 cold start was about 2.2 s (logcat, 15 Sep), but that was measured differently (from logcat timestamps), so the two figures aren't directly comparable. **Caveat:** `TotalTime` measures until the activity draws its first frame (Unity's startup screen), not until the main menu can be used. Runs 2 and 3 are faster than run 1 because Android keeps the APK's files in its file cache after a force-stop.

---

## 3. Performance readings

```bash
# Frame time: FrameTimeSampler logs average and p99 every 600 frames
adb logcat -d -s Unity | grep Baseline

# Thermals
adb shell dumpsys battery | grep temperature            # tenths of a degree C (265 = 26.5 C)
adb shell dumpsys thermalservice | grep -i "Thermal Status"
```

| Reading | Value | Evidence |
|---|---|---|
| Frame time average / p99 | 22.40 ms (median of 42 windows) / 33.3 ms in 36 of 42 windows | `logcat-testplan.txt` (`[Baseline]` lines, 15:59–16:10) |
| Memory (TOTAL PSS) | 191,054 KB (about 187 MB), 16:10 | T3 |
| Battery temperature | 26.5 °C at 16:10 | `dumpsys battery` |
| Thermal status | 0 (none); Adaptive Performance: NoWarning | `dumpsys thermalservice`, overlay in screenshots |

---

## 4. Summary of results

| Test | Result | Notes |
|---|---|---|
| T1 Resume and background | **Pass** (T1a, T1b, T1c) | Home ×10, the notification shade and a full-screen timer all pause and resume correctly |
| T2 Rotation lock | **Pass** | Manifest `screenOrientation=1` in `e8dc2938` |
| T3 Memory footprint | **Recorded** | TOTAL PSS about 187 MB; the same process survived 10 Home cycles (T1a) |
| T4 Cold and warm start | **Pass** | Cold median 264 ms, warm median 87 ms |

**Bugs found during this run:** **BUG-05**, the HUD overlapping the board and swallowing taps (High, open), found in the T1a and T1b screenshots. See `KnownIssues.md`.
