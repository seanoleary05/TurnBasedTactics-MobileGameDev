# QA Evidence Pack (CA3)

**Game:** Turn Based Tactics v0.7.0 (versionCode 7, build ID `e8dc2938`)
**Device:** Samsung Galaxy A15 (SM-A155F), Android 14

| Brief item (1.2) | File | Summary |
|---|---|---|
| Test plan and results | [`test-plan.md`](test-plan.md) | Resume/background (Home ×10, notification shade, full-screen timer), rotation lock, memory footprint, cold/warm start, all scripted with adb. All passed. |
| Performance page (devices, frame time, memory, GC, thermals) | [`performance.md`](performance.md) | Average 22.40 ms (steady 45 fps), p99 33.3 ms; 187 MB PSS; 99 B GC/frame; cold start 264 ms; no thermal warnings |
| Bug list (severity, repro, resolutions, known issues, workarounds) | [`../../../KnownIssues.md`](../../../KnownIssues.md) | 5 bugs (4 fixed, 1 open: BUG-05 HUD overlap) and 3 known gaps |
| Player survey and insights | [`survey-insights.md`](survey-insights.md), raw data [`../FeedbackForm.ods`](../FeedbackForm.ods) | 3 responses (fewer than the 10 asked for), 6 insights: 2 changes shipped, 1 root cause found, 1 partly done |
| Evidence | [`evidence/`](evidence/) | Session logcat, start-time runs, screenshots |

## Evidence files

| File | Used by |
|---|---|
| `evidence/logcat-testplan.txt` | T1a (10 launcher starts, one process, no crash), T1c (timer), frame-time windows, telemetry. Filtered to the game's own lines; other apps' activity was removed for privacy. |
| `evidence/T4-cold.txt`, `evidence/T4-warm.txt` | T4 start times |
| `evidence/T1a-after-10-cycles.png` | T1a, BUG-05, thermal overlay readout |
| `evidence/T1b-shade.png`, `evidence/T1b-after.png` | T1b (personal notifications blurred in the shade screenshot) |
| `evidence/T1c-after-timer.png` | T1c |
