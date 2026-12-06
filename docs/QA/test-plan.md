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

## Signed 0.11.0 on a fresh Android 17 emulator

Package Manager confirmed the official package was initially absent. The 62,734,680-byte release APK installed successfully. Activity Manager reported a cold launch in 4,504 ms. This measures activity launch on the emulator; it does not time the first interactive handset frame. The run restored from Continue, accepted movement and Pulse, and returned to Sanctuary after Home. Save to Menu returned to the title with the saved level and timer. About displayed Jer Power, 0.11.0, emulator model, Non-development and com.jer.rogue. Android Back dismissed About.

[Gameplay](../CA3/signed-emulator/signed-arena.jpg) · [After Home](../CA3/signed-emulator/signed-return.jpg) · [Saved title](../CA3/signed-emulator/signed-title.jpg) · [About](../CA3/signed-emulator/signed-about.jpg) · [After Back](../CA3/signed-emulator/signed-back.jpg)

## Movement response in 0.11.1

A Unity 6000.6.0f1 scene test invoked the actual floating-stick pointer handlers with the gameplay panels closed. At 4% of radius the output was zero. At 8% it was approximately 1.5% of maximum speed, at half radius approximately 36%, and beyond the rim it reached 100%. After overshooting by one additional radius, dragging back 1.5 radii produced about 36% reverse input. Releasing another pointer left that input intact. Releasing the movement pointer set it to zero. These checks measure control response. Player preference still needs a human retest.

## Signed 0.11.1 handset checks, 6 December

The official signed APK installed as an in-place update on the S23 Ultra. Android reported 0.11.1. About identified the game, author, device, non-development build and package. Android Back returned to the title. The arena accepted touch drags and Pulse. Pressing Home early in a run and reopening the game returned to Sanctuary. Save to Menu then returned to the title with Continue. The 32.93-second capture joins three recordings from the phone; the personal launcher is omitted between gameplay and resume.

[About](../CA3/handset/movement-0.11.1/about.jpg) · [Back](../CA3/handset/movement-0.11.1/android-back.jpg) · [Arena](../CA3/handset/movement-0.11.1/arena.jpg) · [Home and return](../CA3/handset/movement-0.11.1/return-from-home.jpg) · [Saved title](../CA3/handset/movement-0.11.1/saved-title.jpg)
