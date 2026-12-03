# Arcane Survivor playtest follow-up

The November playtest workbook records a participant who found movement felt off and wanted upgrades to feel more rewarding. Those comments identify two things to retest. They do not establish the cause or the effect of the changes below.

| Observation | Change to test | Repeatable check |
| --- | --- | --- |
| Small joystick movements felt abrupt | The stick now remaps travel continuously from zero at the dead-zone edge to maximum speed at full travel. The movement script accepts that filtered input directly. | Make small circles, reverse direction, walk near a gem, sprint at full travel and release. Ask the tester how accurately they could steer. |
| Choosing an upgrade lacked feedback | After selection, the HUD briefly names the upgrade and its new level. The existing haptics preference still applies. Arcane Orbit spins as it circles the knight, and an equipped orbit updates damage when Might changes. | Choose an initial unlock and a repeat upgrade. Ask the tester what changed before explaining it. Check the countdown returns and survives pause/resume. |
| Run progression was difficult to see | The objective now shows the current wave and remaining time using the spawner's stage. | Observe transitions at 30, 60 and 120 seconds. Check Victory at 180 seconds and Game Over on defeat. |

## Baseline for comparison

The original 15 November Galaxy S23 Ultra capture contains 2,000 frames. Mean frame time was 33.318 ms, p99 was 34.243 ms, and mean garbage allocation was 390.03 bytes per frame. The revised HUD only formats the elapsed timer on a new second and the level label on a level change. To measure the effect, repeat the same encounter on the same handset and profile with the same build and capture settings. Physical follow-up testing and a second-device check are pending.

## Playtest build and verification

The 1 December playtest uses package com.jer.rogue.playtest, version 0.5.0, code 5, ARM64, minimum API 26 and target API 36. APK inspection confirmed the debuggable flag is absent. Android signature verification passed with the local Android Debug certificate. The final student release still needs the release keystore.

SHA-256: 153966e42895a74ed7adb7dd1850290df84aeef366afdb84ee25f6981c88ebff

Unity opened the menu and game scenes and checked the About content, dismiss button and upgrade notice. The playtest includes pooled Magic Bolt projectiles, asynchronous arena loading, persistent sigils and health bonuses, and landscape rotation in both directions. The original November video predates these changes.

## Progression and projectile checks

On 1 December, two separate Unity 6000.6.0f1 Editor processes used a fresh test profile and the Game scene. The first invoked the victory path twice for the same run and verified that it awarded five sigils exactly once. It also checked that a retired Magic Bolt became inactive and that the pool returned the same object on its next request. The second process loaded the saved five sigils and verified that the player's starting health increased by five. These checks cover saving, reading after process restart and applying the reward. A physical Android relaunch remains to be tested.

## Warden playtest, 2 December 2026

Version 0.7.0 (Android version code 7) adds a warden at each minute mark. The three-minute timer now opens the final encounter. Victory requires all three wardens to be defeated.

The Windows standalone check advanced the spawn clock to the minute boundaries and verified the first warden had 26 HP. Defeating it raised the player level immediately and preserved banked XP. A yellow slinger fired a visible shard, the orbit upgrade stopped at six blades, and a blade collision retired the shard. The checkpoint recorded the slinger, the surviving warden and the number of bosses already spawned. A separate save and relaunch check restored health, XP, upgrade ranks and arena population. Completing the run cleared the checkpoint.

The ARM64 APK installed on an Android emulator. Touching Pause opened Sanctuary. Touching Save & Quit returned to the illustrated start menu with Continue run available. After a cold emulator restart, Continue run reopened the arena and the saved run counter still read one.

![Sanctuary pause screen on Android](warden-pause.png)

![Android start menu immediately after saving](warden-saved-menu.png)

The initial balance gives each warden more health (26, 34, 42), keeps the six-blade cap, and splits bolt upgrades between fire rate and damage. Physical-handset performance and player feedback on encounter difficulty are still pending.


## Eclipse playtest, 2 December 2026

Unity 6000.6.0f1 on Windows ran the same separation calculation on a six-column grid of 22 enemies, spaced 0.72 units horizontally and 0.68 units vertically. Each sample represents 2,000 ticks (44,000 enemy updates). The editor used the Android build target. Each simulated tick invalidated the new position cache. The test excluded rendering, audio, physics simulation and the rest of the frame.

| Crowd steering | Elapsed milliseconds per sample, in order | Median |
| --- | --- | --- |
| 0.7.0 | 186.7, 194.7, 170.2, 157.0, 155.6, 155.1 | 163.6 ms |
| 0.8.0 | 44.0, 42.5, 42.8, 45.3, 46.3, 48.2 | 44.6 ms |

Sampling each rigidbody position once per physics tick reduced median time in this calculation by 72.7%. The sums of squared steering outputs agreed to within 0.0001 over all 44,000 calls. Arena-wide frame time and thermal performance on the physical handset still require a matching capture.

Standalone player checks loaded all 17 sound cues and the music loop, toggled the mix, confirmed a full-health player retains the flask, capped healing at maximum HP and recovered a flask from a saved run in a second process. The previous combat, save and continue checks also passed.

## Encirclement playtest, 3 December 2026

Sixteen basic demons began in the same formation on one side of a stationary knight in a Unity 2D physics trial. Across 50 samples from seconds 6 through 16, pairs closer than one world unit averaged 15.08 in 0.8.0 and 6.82 in 0.9.0. The average number within 1.6 units of the knight fell from 8.00 to 4.08. Enemies occupied an average of 6.48 of eight surrounding sectors in the revised trial. This measures one stationary encounter. Difficulty during a moving human playtest remains to be assessed.

The standalone player applied a hit to the knight and each of the three demon types, checked the impact shader and verified restoration of their usual materials. A rank-one magnet attracted a gem starting 2.1 units away and awarded one XP. Combat, save and continue checks passed in separate player processes.
