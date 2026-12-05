# Playtest feedback

Jer supplied four consented sessions from three testers. One person returned for a second session (CSV data rows 2 and 3). The supplied table was repeated verbatim, so each session appears once. The first session also appears in the original workbook. The anonymised CSV preserves the eight non-identifying survey answers and omits names, student numbers, contact fields and timestamps. [Raw responses](survey-anonymous.csv)

All four sessions reported successful installation and launch. All four answered No to crashes, freezes or other bugs. Combined ratings of movement, smoothness, difficulty and enjoyment were 3, 5, 5 and 4 out of 5. The session mean was 4.25/5. Three sessions lasted five minutes; the fourth supplied “5” without a unit. Device and OS details are self-reported. APK identifiers were not recorded, so these responses cannot certify the signed 0.11.0 build.

| Finding | Development decision | What to check next |
|---|---|---|
| Movement came up in three of four sessions, covering all three people. One described oversensitivity and another described sluggish response. | The joystick now remaps travel outside the dead zone. The comments do not support a global speed increase. | Compare a small steering correction, a full-speed turn and stopping beside a gem on each phone. |
| Two people mentioned upgrades. One wanted a stronger payoff and the other liked them. | Keep the choice system. The HUD names the chosen upgrade, the reward has an audio cue, and Orbit adds visible blades. | Ask testers to describe the effect of an upgrade before offering an explanation. |
| One person could not tell how much health an enemy had left. | The red hit flash confirms contact. Remaining enemy health is a separate open UX issue. A warden-only health indicator is a candidate for testing because it would avoid adding a bar to every demon. | Ask players to estimate the warden’s remaining health after a hit. |
| On a return visit one tester specifically liked the variety of enemies. | Retain the distinct melee, ranged and warden roles in the showcase. | Ask new players to identify which enemy to approach and which projectile they can destroy. |

The rubric asks for at least ten genuine responses. Six more sessions reach ten submissions. Seven new people would bring the distinct tester count to ten. Treat the returning tester as one person when reporting participant counts.
## Movement follow-up in 0.11.1

Three of the four recorded sessions raised movement, with comments ranging from oversensitivity to a sluggish response. The revision starts reading a drag without waiting for Unity's extra UI drag threshold. It moves the stick's input threshold from 10% to 5.5% of its radius, then uses a gentler curve for fine positioning. At half travel the requested speed is about 36% of maximum. A full drag still delivers full speed. If the thumb goes past the rim, the base follows the excess motion, reducing the distance needed to steer back. The physics step reads the current stick value directly.

### Design hypotheses for the next playtest

These are developer questions derived from the implementation. They do not count as survey responses.

| Possible concern | Test task | What to observe |
|---|---|---|
| A small correction near a gem may overshoot it. | Approach a single gem with a short drag and release beside it. | Overshoot distance and whether release stops the knight on the next physics step. |
| A long outward drag may leave a turn feeling delayed. | Drag past the rim, then reverse while avoiding a slinger shard. | Whether the knight turns before the player has to lift and reposition their thumb. |
| Casting Pulse with the other thumb may interrupt steering. | Keep moving in a circle while tapping and releasing Pulse three times. | Whether the movement finger retains control through each cast. |
