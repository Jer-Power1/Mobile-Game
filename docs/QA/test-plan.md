# QA test matrix
| Scenario and procedure | Build / environment | Expected outcome | Observed result |
|---|---|---|---|
| Install 0.10.0 over the playtest package and launch the main activity | Android emulator, 5 December | Android accepts the APK and starts the activity | Install returned Success and Activity Manager accepted the launch |
| Defeat a minute warden, spend a level, intercept a shard with Orbit | Windows standalone, 0.10.0 | One free level, banked XP retained, intercepted shot removed | Passed combat regression |
| Collect a flask at full health, then after damage | Windows standalone, 0.10.0 | Flask remains at full HP, restores up to max on damage | Passed combat regression |
| Aim a grazing bolt past two enemies and move within Magnet range | Windows standalone, 0.10.0 | First enemy takes one hit; one gem slides in and awards one XP | Passed combat regression |
| Save a damaged run, terminate and continue in a fresh process | Windows standalone, 0.10.0 | HP, resources, ranks, flasks and arena state restored; run counted once | Passed save and continue |
| Win the arena, enter Endless, reach minute four and reload | Windows standalone, 0.10.0 | Unlock persists; separate checkpoint retains four spawned wardens | Passed Endless regression |
| Pause by touch, save and cold-restart emulator | Android emulator, 0.7.0 | Continue returns to saved arena | Passed on earlier build; repeat with final APK |
| Home and relaunch the playtest activity during an arena | Galaxy S23 Ultra, Android 16, 0.10.0 | Game returns paused | Arena before Home and Sanctuary on return verified from the screenshots. Audio and timer behaviour were not instrumented. [Before](../CA3/handset/phone-arena.jpg) · [after](../CA3/handset/phone-resume.jpg) |
| Clean install, cold launch, warm launch, full arena and About/Back | Final APK / physical handset | Build info matches, victory reachable, Android navigation works | Pending |
| Home/return, notification shade, interruption and lock/unlock | Final APK / physical handset | Audio returns once, timers and state remain consistent | Pending |
| Rotate both landscape directions; test small movements near cutout | Final APK / physical handset | Controls reachable, UI unclipped, joystick releases | Pending |
| Airplane mode, battery saver and reduced available memory | Final APK / physical handset | Offline game loop remains playable, interrupted state recovers as documented | Pending |
| Ten-minute soak and input latency | Final APK / physical handset | Compare against declared frame target and record actual response | Pending; see performance.md |

Historical result details and scope are in [playtest follow-up](playtest-follow-up.md). For each handset retest record the date, phone, OS, APK identifier, result, and evidence filename.
