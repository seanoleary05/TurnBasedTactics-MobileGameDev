# Turn Based Tactics (CA3 Final Prototype)

A micro turn-based tactics game for Android. You command a squad of three units on a 6×8 board through three levels: **Skirmish** (3 enemies), **Flanked** (4 tougher enemies attacking from the sides) and **Last Stand** (5 enemies that hit harder). Defeating enemies earns coins, which you spend on upgrades that make your squad hit harder in the next battle.

- **Release tag:** `v0.3-CA3`
- **Version:** 0.7.0 (versionCode 7)
- **Engine:** Unity 6.6 (6000.6.0f1), 2D URP
- **Platform:** Android only, sideloaded (no store upload)
- **Package name:** `com.seanoleary.turnbasedtactics`

## Device targets

| | |
|---|---|
| Test device | Samsung Galaxy A15 (SM-A155F), MediaTek Helio G99 / Mali-G57 MC2, Android 14 |
| Minimum Android | 8.0 (API 26) |
| Target API | 36 |
| Architecture | ARM64 only, IL2CPP |
| Graphics API | Vulkan |
| Orientation | Portrait, locked |
| Frame-rate target | 60 fps (`Application.targetFrameRate`) |
| Thermals | Adaptive Performance (Google Android provider). The battle screen shows a frame time and thermal overlay. |
| Internet | Not needed to play. The game makes no network calls and has no analytics or ads SDKs. The only link, **Feedback Form** on the main menu, opens the player survey in the browser. |

## Controls

| Action | How |
|---|---|
| Start the game | Main menu: tap **Start** |
| About / Build Info | Main menu: tap **Info**. It shows the game title, version, build ID, device, OS, RAM, screen and safe area. Tap **Close** or press Back to close it. |
| Give feedback | Main menu: tap **Feedback Form** (opens the survey in the browser) |
| Select a unit | Tap one of your (blue) units. Its tile turns yellow. |
| Move | Tap a blue tile |
| Attack | Tap a red tile (an enemy in range) |
| Wait / deselect | Tap anywhere else. A unit that has moved is then done for the turn. |
| End your turn | Tap **End Turn** (the turn also ends when every unit has acted) |
| Pause / resume | Android Back button, or leaving the app (Home, a call, the notification shade): it pauses automatically. Tap **Resume** to continue. |
| Upgrade | Tap **Upgrade (cost)** when you have enough coins. Each level gives +1 attack. |
| Next level / replay | After a win, tap **Next level**. After a defeat, tap **Retry** to replay the same level. After level 3, **Play again** returns to level 1. Progress, coins and upgrades are saved. |

**Settings (battle screen):** text size (Small, Medium, Large) and a haptics on/off toggle. Both are saved.

## Build steps

1. Install Unity **6000.6.0f1** with Android Build Support (OpenJDK, Android SDK and NDK).
2. Clone the repo and check out the tag:
   ```
   git clone https://github.com/seanoleary05/TurnBasedTactics-MobileGameDev.git
   cd TurnBasedTactics-MobileGameDev
   git checkout v0.3-CA3
   ```
3. Open the folder in Unity Hub.
4. Open **File > Build Profiles** and select **Android Release**. Check that the Scene List is `MainMenu` (0) then `SampleScene` (1).
5. In **Player Settings**, check:
   - **Other Settings:** Scripting Backend **IL2CPP**, Target Architectures **ARM64** only, Version **0.7.0**, Bundle Version Code **7**. Raise the version code for every build you share, or it will not install over the old one.
   - **Resolution and Presentation:** Default Orientation **Portrait**.
   - **Publishing Settings:** Custom Keystore pointing at `~/user.keystore`, alias `mygame`. The keystore and its passwords are **not** in the repo (see [Keystore](#keystore)).
6. Make sure **Development Build** is off, click **Build**, and save the APK as `Builds/Final/TurnBasedTactics.apk`.
7. Install: copy the APK to the phone and open it (allow installs from unknown sources), or run:
   ```
   adb install -r Builds/Final/TurnBasedTactics.apk
   ```

## Keystore

The release keystore (`user.keystore`, alias `mygame`, valid until 2076) is kept outside the repo at `~/user.keystore`, and its passwords are never committed. Only the certificate fingerprints are recorded, in `docs/README.md`, so a build can be checked against them:

```
apksigner verify --print-certs Builds/Final/TurnBasedTactics.apk
```

## Project layout

| Path | Contents |
|---|---|
| `Assets/Scenes/` | `MainMenu` (boot scene) and `SampleScene` (the battle) |
| `Assets/Scripts/` | Gameplay (`TurnManager`, `GridManager`, `Unit`, `Tile`, `Levels` (the three level definitions)), input, lifecycle (`LifecycleGuard`, `PauseMenu`), safe area, haptics, text scaling, `BuildStamp` |
| `Assets/Scripts/MainMenu/` | Play (async scene load), Info panel, feedback link |
| `Assets/Scripts/Performance/` | `ThermalOverlay` (frame time and Adaptive Performance thermal readout) |
| `Assets/Scripts/Economy/` | Wallet, save/load (PlayerPrefs), HUD, stub shop |
| `Assets/Scripts/Telemetry/` | Local event log (logcat plus `telemetry.log`) |
| `docs/CA1/`, `docs/CA2/` | Earlier assessments: install proof, performance baseline, telemetry map, CA2 journal |

## Submission layout (CA3)

| Path | Contents |
|---|---|
| `Builds/Final/TurnBasedTactics.apk` | Release-signed APK (ARM64, IL2CPP) |
| `Docs/QA/` | Test plan and results, performance page, bug list, survey responses and insights |
| `Docs/Journal/` | Reflective development journal |
| `Docs/Slides/` | Showcase slides (PDF) |

## Save data and telemetry

- Coins, upgrade level, text size and the haptics setting are saved in PlayerPrefs. The wallet saves on every change and when the app is paused.
- Telemetry is local only. Events print to logcat with the tag `[telemetry]` and are appended to `telemetry.log` in the app's persistent data folder. See `docs/CA2/Economy_Telemetry_Map.md`.
  ```
  adb logcat -s Unity | grep telemetry
  ```
- Frame time: `FrameTimeSampler` logs the average and p99 every 600 frames.
  ```
  adb logcat -s Unity | grep Baseline
  ```

## Known issues

See [KnownIssues.md](KnownIssues.md).

## AI assistance

I used Claude (Anthropic) during development. I asked it to:
- Assess the project against the CA2 and CA3 briefs.
- Draft `Info.cs` (device info panel) and `StartGame.cs` (async scene load from the main menu).
- Diagnose why the Info button disappeared at runtime (a second `Info` component was hiding its own button).
- Help structure and edit the reflective journals, and draft this README, `KnownIssues.md`, the performance baseline and the telemetry map from my code, commits and profiler captures.

I checked the code by compiling it and testing it in the editor and on my phone. I wired the main menu scene myself. I checked every figure in the documents against my own captures; values that were not measured are marked as not measured.
