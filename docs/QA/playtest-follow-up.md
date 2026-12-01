# Arcane Survivor playtest follow-up

The November playtest workbook records a participant who found movement felt off and wanted upgrades to feel more rewarding. Those comments identify two things to retest. They do not establish the cause or the effect of the changes below.

| Observation | Change to test | Repeatable check |
| --- | --- | --- |
| Small joystick movements felt abrupt | The stick now remaps travel continuously from zero at the dead-zone edge to maximum speed at full travel. The movement script accepts that filtered input directly. | Make small circles, reverse direction, walk near a gem, sprint at full travel and release. Ask the tester how accurately they could steer. |
| Choosing an upgrade lacked feedback | After selection, the HUD briefly names the upgrade and its new level. The existing haptics preference still applies. Arcane Orbit spins as it circles the knight, and an equipped orbit updates damage when Might changes. | Choose an initial unlock and a repeat upgrade. Ask the tester what changed before explaining it. Check the countdown returns and survives pause/resume. |
| Run progression was difficult to see | The objective now shows the current wave and remaining time using the spawner's stage. | Observe transitions at 30, 60 and 120 seconds. Check Victory at 180 seconds and Game Over on defeat. |

## Baseline for comparison

The original 15 November Galaxy S23 Ultra capture contains 2,000 frames. Mean frame time was 33.318 ms, p99 was 34.243 ms, and mean garbage allocation was 390.03 bytes per frame. The revised HUD only formats the elapsed timer on a new second and the level label on a level change. To measure the effect, repeat the same encounter on the same handset and profile with the same build and capture settings. Physical follow-up testing and a second-device check are pending.
