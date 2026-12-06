# Arcane Survivor

**Arcane Survivor** is a 2D, top-down arena-survival game made in **Unity 6.6** for SETU's Mobile Game Development module. The player controls a staff-wielding knight, survives waves of demons, collects XP gems, and chooses weapon or passive upgrades. The current playable goal is to **survive three minutes and defeat all three red wardens**.

**Repository:** https://github.com/Jer-Power1/Mobile-Game  
**Platform:** Android (sideloaded APK; no store release)

## Gameplay and controls

1. Choose **Begin run** from the main menu.
2. Move the knight using the **floating virtual joystick**: touch and drag within the left portion of the screen. The joystick appears wherever the drag begins. A small drag steers slowly. At full extension the base follows excess thumb travel, so dragging back starts a turn sooner. Lifting the movement finger stops the knight. Keyboard movement (WASD or arrow keys) is also available for Editor testing.
3. Weapons fire automatically. Defeat demons, collect the dropped blue XP gems, and choose one of the offered upgrades when levelling up.
4. Defeat the wardens that arrive at 1:00, 2:00 and 3:00 to reach **Victory**, or lose all health to reach **Game Over**.
5. Use **Pause / Resume** during a run, or **Save to Menu** to return to the start menu. Choose **Continue run** there to restore the checkpoint, including after relaunch. After a run, use **Play Again** or **Main Menu**, as available.

Red flasks restore up to 20 HP. Each ordinary demon has a 10% drop chance, and every warden drops one. A full-health knight leaves the flask on the field. Uncollected flasks are saved with the run. The start menu includes a persistent sound switch for music and effects.

When the blue mana gauge fills, tap **Cast pulse** to hit nearby enemies. Mana recharges during active play. The gold XP gauge tracks progress toward an upgrade.

**Endless mode** unlocks after the first arena victory, including victories saved in earlier versions. The title screen has separate arena and Endless buttons and checkpoints. Endless runs continue until defeat. A warden arrives each minute with eight more HP than the previous one. New ordinary enemies gain one HP per elapsed minute. Movement gains 8% of base speed each minute up to +48%, and the ordinary spawn population is capped at 24.

Each completed minute earns one sigil, and victory earns two more. Every three lifetime sigils grant five additional starting HP, up to 15. The outcome screen shows earned sigils. The next run reads the saved ward bonus.

Gems accelerate toward the knight from 1.5 units away. Each of four Gem Magnet ranks extends this range by 0.8 units, up to 4.7 units. The knight and demons briefly flash red when hurt. In groups, basic demons alternate between closing in and circling the knight. Enemy movement gains 10% speed at one minute and 20% at two minutes. Small yellow slingers keep their distance and fire aimed shards. Any weapon or the manual pulse can shatter a shard. Red wardens move slowly, have 26, 34 and 42 HP respectively, and each grants an immediate upgrade choice while preserving banked XP.

| Upgrade | Effect |
| --- | --- |
| Magic Bolt | Bolts travel at 12 units per second and lead moving targets by up to 0.45 seconds. Each rank adds 12% of the starting fire rate. Every other rank adds damage. |
| Arcane Orbit | Ranks 1 through 6 each add a sawblade. The final two ranks increase damage. |
| Rift Lance | Fires a violet horizontal strike on the side of the nearest enemy. Ranks increase reach, width and damage. |
| Pulse Mastery | Each of five ranks adds one base damage, 0.35 units of radius and 1.2 mana per second to the manual cyan pulse. A full recharge takes 12.5 seconds initially and about 7.1 seconds at rank five. |

Passive choices include Might, Haste and Swift Boots. The knight and demons use animated sprites. Enemy AI combines chasing and separation, while the spawner limits active enemies and increases pressure in stages to reduce overcrowding.

## Development environment and Android targets

| Item | Configuration |
| --- | --- |
| Unity Editor | **6000.6.0f1 (Unity 6.6)** |
| Build platform | Android |
| Orientation | Landscape |
| Input | Unity Input System (New) |
| Rendering | 2D URP |
| Scripting backend | IL2CPP |
| Target architecture | ARM64 |
| Distribution | APK, with **Build App Bundle** disabled |
| Package name | `com.jer.rogue` |
| Original test device | Samsung Galaxy S23 Ultra |

**Build identity.** The current project settings specify version 0.11.2 and Android version code 14. The archived CA2 playtest APK reports 0.1.0, code 1, minimum API 26, target API 36 and debuggable enabled. The [revised Android playtest and corrected CA2 evidence ZIP](https://github.com/Jer-Power1/Mobile-Game/releases/tag/ca3-playtest-2026-12-01) include the post-assessment changes. The playtest uses a separate package ID and a local Android test certificate.

On Android the game selects Low, Mid or High at launch, using reported system memory. Pause > Settings lets you cycle through Auto, Low, Mid and High. Balanced targets 30 FPS. High FPS targets 60 FPS on Mid and High and caps render scale at 0.8. Low retains its 30 FPS target. The selected mode persists across restarts. Actual frame rate depends on device and workload.

## CA3 preparation

The [submission checklist](docs/QA/submission-checklist.md) links the marking requirements to evidence. See the [performance report](docs/QA/performance.md), [showcase slides](docs/Slides/Arcane-Survivor-CA3.pdf), [recording guide](docs/Slides/recording-notes.md) and [reflective journal draft](docs/Journal/reflective-journal-draft.md).

## Build a release APK

1. Open the repository in **Unity Hub** using Unity **6000.6.0f1**, with Android Build Support, SDK/NDK tools and OpenJDK installed.
2. Open **File > Build Profiles** and select/switch to **Android**.
3. Check that the **MainMenu** and **Game** scenes are enabled in the Scene List, with the menu scene first. Check actual scene names before building.
4. In **Player Settings > Other Settings**, confirm **IL2CPP**, **ARM64**, package name `com.jer.rogue`, landscape orientation, and the intended version/version code.
5. In **Publishing Settings**, select the **current CA2 release keystore and its alias**, entering passwords locally. Keep these credentials outside Git.
6. Disable **Development Build**, **Autoconnect Profiler**, and **Build App Bundle (Google Play)** for the submitted release APK.
7. Click **Build** and place the resulting APK in a clearly named `Releases/` or `Builds/` folder. Record its exact filename, size, and SHA-256 hash for the submitted build.
8. Install and launch the APK on an Android phone. Verify it independently of the Unity Editor.

### Signing-key history and installation

The original **CA1 signing keystore** is no longer available for the CA2 workflow, and a **new keystore** has been created. Android generally refuses an in-place update when the installed APK and replacement APK have the same package name but are signed with different certificates. **Back up any data you want to keep before uninstalling the earlier CA1 app**, then install the new CA2 APK. Use the new keystore consistently for later updates and keep a secure backup of its file and passwords.

For USB installation, connect the Android device with USB debugging enabled, then run:

```bash
adb devices
adb install -r "PATH/TO/ACTUAL-CA2.apk"
```

Replace the path with the actual APK filename. If installation reports a signature mismatch, uninstall the older version **only after considering loss of local app data**, then reinstall. Alternatively, open the APK directly on the phone and allow installation from the chosen file source.

## Progress, economy and local telemetry

Defeated demons drop XP gems. XP is accumulated until a level-up threshold is met; the threshold's XP cost is deducted, excess XP is retained, and the player chooses a free weapon or passive upgrade. The initial level-up threshold is 5 XP, increasing by 3 XP for subsequent levels with the current default settings. This is **in-game progression**, not real-money purchasing.

The game has a local telemetry implementation using Unity Console messages prefixed `[telemetry]` and an optional `telemetry.log` stored in `Application.persistentDataPath`. Events include `session_start`, `level_start`, `level_up`, `upgrade_purchased` (the name refers to a **free upgrade selection**, not an IAP), `level_complete`, and `level_fail`. No third-party analytics SDK is required. See `docs/CA2/Economy_Telemetry_Map.md`.

Open **Pause** and choose **Save to Menu** to return to the menu. **Continue run** restores the last checkpoint, including position, HP, XP, equipment, mana, wave time, surviving enemies and dropped gems. A victory or defeat closes the checkpoint and records the result. A new process can read the checkpoint from local PlayerPrefs. Transient projectiles and attack cooldowns restart on entry.

## CA2 evidence and documentation

The CA2 rubric requires all of the following in the **Moodle submission ZIP**:

```text
APK/                     Release-signed IL2CPP + ARM64 APK
Video/                   3–5 minute gameplay recording (MP4 or link)
Docs/Performance_Baseline.md
Docs/Economy_Telemetry_Map.md
Docs/Reflective_Journal.md
README.md
KnownIssues.md
LINKS.txt                 GitHub repository URL and exact release tag
```

Additionally, supply an **on-device screenshot** identifying the device, and a **tagged GitHub release**. The gameplay recording should demonstrate boot, menu, a complete run, pause/resume, and quit/relaunch. The performance baseline must contain *measured* phone data (including average and 99th-percentile frame time, CPU/GPU, allocations, memory, draw calls, thermal soak, startup time and one before/after optimisation). Do not replace unmeasured fields with estimates.

CA1 background documents are kept in `docs/CA1/`, including the original installation proof, store-asset checklist, descriptions and privacy statement. The project's earlier development journal is under `docs/dev-journal.md`.

## Known issues and current verification status

See **[KnownIssues.md](KnownIssues.md)** for the full issue list, severity, workarounds and outstanding verification. In particular, Magic Bolt projectiles use a bounded pool; enemies and XP gems still use instantiation, and the Android lifecycle/performance evidence must be verified on device. A visually spinning Arcane Orbit sawblade may also need additional polish.

## AI assistance and attribution

The cloister and eclipse title illustrations and upgrade artwork were generated for Arcane Survivor. The 24-second Moonfall score and 17 sound cues were synthesized for this project. The framed UI controls were created for its landscape layout.

ChatGPT was used as a **development assistant** to help draft, debug and revise Unity C# scripts, propose UI layouts and enemy balancing, and structure technical documentation and reflective writing. The project owner is responsible for reviewing the resulting code, integrating it into Unity, playtesting behaviour and measuring performance. AI assistance does **not** substitute for device test evidence. Any externally sourced art, packages or code should also be credited in the final project documentation as appropriate.

## Security

Never commit `.keystore`, `.jks`, signing passwords or Unity-generated `*_BackUpThisFolder_ButDontShipItWithYourGame/` directories. Store the **new** Android release key securely outside the repository with a backed-up copy.

## Android launcher and listing artwork

The Android launcher uses the game’s blue XP gem over the Pulse rings and displays the title Arcane Survivor. The [512 × 512 listing icon](docs/CA3/store/arcane-survivor-icon.png) and [1024 × 500 feature graphic](docs/CA3/store/arcane-survivor-feature.png) are included for publication readiness.
