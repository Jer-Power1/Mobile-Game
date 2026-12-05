# Release rehearsal
The following results apply to inspected binaries on 5 December 2026.

| APK | Package / version code | ARM64 / target API | Debuggable | Signer |
|---|---|---|---|---|
| 0.10.0 playtest | com.jer.rogue.playtest / 11 | Yes / 36 | Flag absent | Android Debug |
| Local 0.9.0 release candidate | com.jer.rogue / 9 | Yes / 36 | Flag present | Certificate SHA-256 begins 3cf3e295 |
| Archived 0.1.0 | com.jer.rogue / 1 | Yes / 36 | Flag absent | Certificate SHA-256 begins 60e321a8 |

Android build-tools 36.0.0 aapt and apksigner supplied these results. The playtest SHA-256 is 1384b8440142937a6159704989dd5085361c34dd26099ab59c941feb6f3a4e56. The root README records a deliberate key change after CA1. Verify the final signer against the official 0.9.0 APK (current key), and document the older CA1 incompatibility. Android rejects an in-place update when the signing certificate differs.

- [ ] Official package and version code above every previously installed candidate.
- [ ] Intended release key verified, securely backed up outside the repository.
- [ ] Development Build, autoconnect, script debugging and debug capture disabled. Verify the built manifest.
- [ ] Back and Home tested. Menu action makes its destination clear.
- [ ] About shows the actual version, device and build identity.
- [ ] Merged permissions reviewed against the privacy statement.
- [ ] Target API and ARM64/IL2CPP verified on the final artifact.
- [ ] Adaptive launcher foreground/background checked on the phone home screen.

Follow with a clean install, full session and final capture. Use the exact same APK for the dossier, footage and release asset.
