# Release rehearsal
The following results apply to inspected binaries on 5 December 2026.

| APK | Package / version code | ARM64 / target API | Debuggable | Signer |
|---|---|---|---|---|
| Signed 0.11.1 candidate | com.jer.rogue / 13 | Yes / 36 | Flag absent | Same release certificate as installed 0.9.0 and 0.11.0 |
| Signed 0.11.0 candidate | com.jer.rogue / 12 | Yes / 36 | Flag absent | Matches installed official 0.9.0, SHA-256 begins 3cf3e295 |
| 0.10.0 playtest | com.jer.rogue.playtest / 11 | Yes / 36 | Flag absent | Android Debug |
| Local 0.9.0 release candidate | com.jer.rogue / 9 | Yes / 36 | Flag present | Certificate SHA-256 begins 3cf3e295 |
| Archived 0.1.0 | com.jer.rogue / 1 | Yes / 36 | Flag absent | Certificate SHA-256 begins 60e321a8 |

Android build-tools 36.0.0 aapt and apksigner supplied these results. The playtest SHA-256 is 1384b8440142937a6159704989dd5085361c34dd26099ab59c941feb6f3a4e56. The root README records a deliberate key change after CA1. Verify the final signer against the official 0.9.0 APK (current key), and document the older CA1 incompatibility. Android rejects an in-place update when the signing certificate differs.

- [x] Official package and version code above every previously installed candidate.
- [ ] Intended release key verified, securely backed up outside the repository.
- [x] Development Build, autoconnect, script debugging and debug capture disabled. Verify the built manifest.
- [x] Back and Home tested on the signed APK in the Android emulator. Menu action makes its destination clear.
- [x] About in the signed APK on the Android emulator shows the actual version, device and build identity.
- [x] Merged permissions reviewed against the privacy statement.
- [x] Target API and ARM64/IL2CPP verified on the final artifact.
- [ ] Adaptive launcher foreground/background checked on the phone home screen.

Follow with a clean install, full session and final capture. Use the exact same APK for the dossier, footage and release asset.

## Signed candidate

`Builds/Final/ArcaneSurvivor-0.11.0-release-arm64.apk` is 62,734,680 bytes. SHA-256 `954aa056e4bc42de9094008c448c6622bb18fef5db62c53741cad94e1c1bd5de`. Android build-tools verified both v2 and v3 signatures. Signer SHA-256 `3cf3e295111577dd49b5eeaeed5a12aa364e803e5e7524544335bd6ab61986b3` matches the installed official 0.9.0 APK on the S23 Ultra. Package `com.jer.rogue`, version code 12, min API 26, target 36 and ARM64. Unity built both scenes using IL2CPP with no development, profiler or debugging options. Final APK manifest inspection found no debuggable flag.

## Movement release candidate, 6 December

`Builds/Final/ArcaneSurvivor-0.11.1-release-arm64.apk` is 62,738,776 bytes. SHA-256 `9a20b4be654a66cbbab4517599a3516037c27193c2ffdda335e840c879650f15`. Android v2/v3 verification passed. Certificate SHA-256 starts with `3cf3e295`. This is the official ARM64 package, version code 13. The S23 accepted it as an update and ran the signed-build short capture.
