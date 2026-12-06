# Playtest feedback

The Forms export contains ten distinct response IDs and ten affirmative consent answers. Eight different names were supplied, one named tester responded twice and one entry gave no name. Each CSV data row corresponds to the same numbered response in the export. The CSV contains the eight survey answers from device through consent. [Anonymised responses](survey-anonymous.csv)

All ten sessions reported successful installation and launch, and all ten reported no crashes, freezes or other bugs. The combined rating for controls, smoothness, difficulty and enjoyment averaged 3.7/5 (range 2–5). The form did not collect APK versions or separate scores for each category. It cannot establish whether a particular change improved the rating.

| Finding | Response IDs | Development decision and evidence |
|---|---|---|
| Six responses raised movement. Two explicitly described sensitivity or excessive speed, while one described a sluggish response. | 1, 3, 4, 7, 8, 10 | The 0.11.1 stick revision reduces the input threshold and gives finer control near the centre. Full deflection retains full speed. The pointer tests verify that curve. A player retest is still needed to judge feel. |
| Upgrades were liked in two sessions. A third wanted a more rewarding payoff. | 1, 2, 5 | Keep the choices and make the result visible. Orbit adds blades, and the HUD and audio announce the reward. Ask players what changed after their next selection. |
| A player could tell they hit an enemy but wanted to know its remaining health. | 2 | The hit flash signals contact. Remaining health is an open UX issue. Test a warden health indicator before adding bars to the whole crowd. |
| Enemy types were a highlight for one returning tester. Another liked the enemies, and a third wanted more. | 3, 5, 8 | Retain the melee, ranged and warden roles. Ask players to identify how each changes their movement before expanding the roster. |
| Two sessions described enemies bunching together. One said this made the run drag. | 6, 9 | The current steering combines approach and separation. In a stationary trial, average close pairs fell from 15.08 to 6.82. The trial measures spacing. Whether late waves feel better needs a player retest. |
| Installation succeeded in every reported session, including the two sessions rated 2 or 3 that mentioned crowding or excessive speed (9 and 10). | 1–10 | Preserve the install-and-launch smoke test. Track steering and crowding separately from stability so a crash-free session does not conceal a poor play experience. |

The decisions above compare feedback with the current implementation. The export does not establish which APK each tester played or when they saw a particular feature. [Issue register](bugs.md) · [Control tests](test-plan.md) · [Performance evidence](performance.md)

## Movement follow-up in 0.11.1

Three of the first four sessions raised movement, with comments ranging from oversensitivity to a sluggish response. The revision starts reading a drag without waiting for Unity's extra UI drag threshold. It moves the stick's input threshold from 10% to 5.5% of its radius, then uses a gentler curve for fine positioning. At half travel the requested speed is about 36% of maximum. A full drag still delivers full speed. If the thumb goes past the rim, the base follows the excess motion, reducing the distance needed to steer back. The physics step reads the current stick value directly.

### Design hypotheses for the next playtest

These are developer questions derived from the implementation. They do not count as survey responses.

| Possible concern | Test task | What to observe |
|---|---|---|
| A small correction near a gem may overshoot it. | Approach a single gem with a short drag and release beside it. | Overshoot distance and whether release stops the knight on the next physics step. |
| A long outward drag may leave a turn feeling delayed. | Drag past the rim, then reverse while avoiding a slinger shard. | Whether the knight turns before the player has to lift and reposition their thumb. |
| Casting Pulse with the other thumb may interrupt steering. | Keep moving in a circle while tapping and releasing Pulse three times. | Whether the movement finger retains control through each cast. |
