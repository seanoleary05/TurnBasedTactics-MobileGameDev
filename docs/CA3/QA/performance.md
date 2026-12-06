# Performance Page (CA3)

**Build:** final v0.7.0, versionCode 7, build ID `e8dc2938`, release (not debuggable), IL2CPP, ARM64.
**Device:** Samsung Galaxy A15 (SM-A155F). MediaTek Helio G99, Mali-G57 MC2, 4 GB RAM (3.7 GB visible to the OS), Android 14, Vulkan, 1080 × 2340 at 90 Hz.
**Session measured:** 6 Dec 2026, 15:59 to 16:10 (about 11 minutes, one process, PID 17900), recorded during the QA test run (`test-plan.md`). Evidence: `evidence/logcat-testplan.txt`.
**Settings:** `Application.targetFrameRate = 60`, URP render scale 1.0, MSAA off.

Earlier figures come from the CA2 Unity Profiler captures (v0.3.0, 9 and 15 Nov) and are marked **CA2**.

---

## 1. Frame time

Measured with `FrameTimeSampler`, which logs the average and p99 of every 600 frames (`[Baseline]` lines in logcat).

| Measure | CA2 (v0.3.0, 15 Nov) | **CA3 (`e8dc2938`, 6 Dec)** |
|---|---|---|
| Average frame time | 22.19 ms | **22.40 ms** (median of 42 steady windows; range 22.29–23.16 ms) |
| Effective frame rate | about 45 fps | about 45 fps |
| p99 frame time | 22.36–22.45 ms | **33.3 ms in 36 of 42 windows**; 22.3–22.5 ms in the other 6 |
| Worst frame (Profiler) | 938.3 ms → 64 ms after the font fix | not re-profiled |

46 windows were logged. 4 were left out of the steady figures because they include a Home or notification-shade interruption from QA tests T1a and T1b (averages 32–41 ms while the app was in the background).

**Reading.**
- **The average is very steady.** Across 11 minutes it never left the 22.3–23.2 ms band. That's about 2 refreshes of the 90 Hz panel (2 × 11.1 = 22.2 ms), so the game runs at a locked 45 fps rather than the 60 fps target. The CPU frame was 21.97 ms in the CA2 capture, which is mostly waiting for that refresh, not game work.
- **The p99 got worse since CA2: 22.4 → 33.3 ms.** 33.3 ms is exactly 3 refreshes. In most 10-second windows, at least 1% of frames (6 or more of 600) miss the second refresh and wait for a third. The player sees this as an occasional small judder, not a freeze. Likely causes are frame pacing (a 60 fps target doesn't divide evenly into 90 Hz) or the extra on-screen work since CA2. **Not yet confirmed.**
- **Next step (not done for CA3):** set the target to a divisor of the panel rate (45 or 90) or turn on Optimized Frame Pacing, then compare p99 with the same logcat method.

## 2. Memory

| Measure | Value | Source |
|---|---|---|
| **TOTAL PSS** | **191,054 KB (about 187 MB)** | `adb shell dumpsys meminfo` at 16:10, during a battle (paused) |
| TOTAL RSS | 121,836 KB | same |
| Swap PSS | 124,304 KB | same: Android had moved much of the idle process into compressed swap (zram) |
| Native heap / Java heap / Graphics | 5,656 / 384 / 1,780 KB (PSS) | same |
| Peak reserved memory, CA2 | 216 MB | Unity Profiler, 15 Nov |

**Reading.** About 187 MB is a modest footprint for a 4 GB phone. The large swap figure means Android compressed pages the game wasn't using during the paused test, which is normal and not a leak. The game held the same process through 10 Home cycles without being killed (QA test T1a).

## 3. GC allocations

| Measure | Value | Source |
|---|---|---|
| GC alloc per frame | **99 B** in a typical battle frame | CA2 Profiler capture, 15 Nov |
| GC.Collect in capture | none | CA1 capture, 28 Sep |

**How it is kept low:** the turn manager reuses its lists (`reach`, `targets`, `uiHits`) instead of creating new ones, `FrameTimeSampler` sorts into a reused buffer, and the Info screen builds its text once with a reused `StringBuilder` when it opens.
**Known allocation:** `ThermalOverlay.Update()` builds a new string every frame. It's a debug overlay; the fix is `TMP_Text.SetText` with number arguments, or removing it from release builds. Not re-profiled for CA3.

## 4. Start-up

| Measure | CA3 runs (ms) | **Median** | Source |
|---|---|---|---|
| Cold start (`am start -W`, TotalTime) | 401, 259, 264 | **264 ms** | QA test T4a, `evidence/T4-cold.txt` |
| Warm start | 70, 110, 87 | **87 ms** | QA test T4b, `evidence/T4-warm.txt` |

TotalTime ends when the activity draws its first frame (Unity's startup screen), not when the menu can be used.

## 5. Thermals and battery

| Measure | Value | Source |
|---|---|---|
| Battery temperature at 16:10, after about 17 minutes of testing (this process running since about 15:57) | **26.5 °C** | `dumpsys battery` (`temperature: 265`) |
| Android thermal status | **0 (none)** | `dumpsys thermalservice` |
| Adaptive Performance warning (on screen) | **NoWarning**, temperature level 0.54, trend 0.00 | `ThermalOverlay`, screenshots `T1a-after-10-cycles.png` and `T1b-after.png` |
| CA2 10-minute soak | 23.0 °C at the start and at the end, no throttling | CA2 performance baseline |

**Reading.** No throttling at any point. The phone was on USB power during the CA3 session, which adds some heat, and it still reported no thermal status. A small turn-based board at 45 fps leaves plenty of thermal headroom on this phone.

**Mitigation status (honest):** Adaptive Performance (Google Android provider) is installed and the overlay shows its warning level, but **the game doesn't yet lower resolution or frame rate when the warning rises**. The plan: at `ThrottlingImminent`, drop the URP render scale to 0.75; at `Throttling`, drop to 30 fps. Given the readings above, this was ranked below the bugs that players can see.

## 6. Build size

| Build | APK size |
|---|---|
| v0.1.0 (28 Sep) | 58.8 MB |
| v0.3.0 (CA2) | 33.1 MB |
| **v0.7.0 final (`e8dc2938`)** | **33.4 MB** |

## 7. Summary against the CA3 guardrails

| Guardrail | Status |
|---|---|
| Sensible frame cap, stable frame times | Capped at 60; steady 45 fps on the 90 Hz panel. p99 of 33.3 ms shows occasional 3-refresh frames. **Partly met.** |
| Lifecycle resilience | Pause on Home, the notification shade and a full-screen interruption, with a correct resume (T1a, T1b, T1c pass). **Met for what was tested.** |
| Memory, no per-frame allocation | About 187 MB PSS; 99 B/frame (CA2). One known per-frame allocation in the debug overlay. **Mostly met.** |
| Thermals and battery | No throttling or warnings; no automatic scaling yet. **Measured; mitigation not built.** |
| Input and UI (48 dp, safe areas, no rotation drift) | Portrait locked (T2 pass) and safe area applied. **HUD overlaps the board and the Upgrade button is under 48 dp (BUG-05, open).** |
