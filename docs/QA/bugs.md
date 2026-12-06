# Issues and retests
| Severity | Reproduction or observation | Decision / fix | Retest and status |
|---|---|---|---|
| Release blocker | Inspect the 0.10.0 playtest certificate and package | Produce an official release-signed build from the selected final source | Resolved for signed 0.11.0. Android verified both v2 and v3, and the certificate matches the official game installed on the S23 Ultra. See release-checklist.md |
| High evidence risk | Compare handset p99 and thermal results for the final run | Repeat equivalent captures and record the soak and traces | Open; short handset opening samples and a Perfetto capture are available; final late-wave comparison remains open |
| Medium gameplay | A grazing Magic Bolt could miss a moving demon | Sweep the path, slightly lead moving demons and raise bolt speed from 8 to 12 | Windows test hit the nearer of two demons once, leaving the other unharmed; phone retest pending |
| Medium gameplay | Many melee demons converged on the same spot | Alternate circling and approach, then limit ordinary late-wave population | Fixed in the stationary trial; close pairs averaged 6.82 versus 15.08 previously |
| Medium UX | Six of ten responses raised movement. Three discussed upgrade appeal, with mixed feedback | Remap joystick dead zone; show upgrade and level, update orbit visuals and play reward cues | Implemented; perceived improvement awaits participant retest |
| Low UX | Pause action reads Save & Quit but returns to title | Changed the pause action to Save to Menu in source | Passed on the signed APK in the Android emulator; Save to Menu returned to the title with Continue available |
| Medium UX | One tester could not tell how much health an enemy had left | Hit flashes show contact; remaining warden health is still unclear | Open. Test a warden-only indicator before adding more HUD elements. |

Severity is a preparation assessment. Record any blocker discovered on the final handset build before hand-in.
