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
