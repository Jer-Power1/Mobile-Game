# Arcane Survivor — CA2 Performance Baseline

**Capture date:** 15 November 2026  
**Source:** Unity Profiler connected to Samsung SM-S918B (Android Development Build).

## Device Information

| Metric | Result |
|---|---|
| Device | Samsung Galaxy S23 Ultra (SM-S918B) |
| Android version | 16 |
| Processor / SoC | Snapdragon 8 Gen 2 for Galaxy (model specification; not verified on device) |
| RAM | Not yet verified for this handset |
| Battery health estimate | Not yet measured |
| APK version | Playtest APK filename 0.5.0; packaged Android version 0.1.0, code 1, debuggable. Installed capture version unverified. |
| APK size | 66,360 KB (approximately 64.8 MiB) |
| Screen resolution / render scale | Landscape; exact values not yet recorded |

## Performance Measurements

| Metric | Result |
|---|---|
| Selected frame time | **33.73 ms (~29.6 FPS)** |
| Average frame time | **33.318 ms**, 2,000 frames |
| 99th-percentile frame time | **34.243 ms**, nearest-rank percentile |
| CPU frame time | 33.73 ms, selected frame including waits |
| GPU frame time | Not reported by Profiler |
| WaitForTargetFPS | 28.11 ms, selected frame |
| GC allocations/frame | 390.03 bytes mean; 111,209 bytes maximum |
| Unity total used memory | **389.7 MB**, selected frame |
| Texture memory | **132.0 MB**, selected frame |
| Peak memory | 411,773,574 bytes (392.70 MiB), Unity Total Used Memory across this capture |
| Draw calls/batches | Both counters returned zero throughout the capture; rendering workload remains unverified |
| Cold-start time | Not yet measured |

The aggregate timings come from the original Unity capture in `ProfilerCaptures/Mobile Game_2026-11-15_20-34-04.data`. Unity's Profiler API returned 2,000 positive frame durations from thread index 0. The mean is the arithmetic average. The 99th percentile is the 1,980th value in ascending order. These figures describe the recorded interval.

## Thermal Test

| Metric | Result |
|---|---|
| Starting battery temperature | Not yet measured |
| Temperature after 10 minutes | Not yet measured |
| Temperature increase | Not yet measured |
| Thermal throttling observed | Not yet evaluated |

## Performance Optimisation

**Bottleneck investigated:** The selected Android frame took 33.73 ms, including 28.11 ms in `WaitForTargetFPS`. This suggests that frame pacing or a frame-rate limit may be influencing performance, but the cause needs verification.

**Changes implemented:** Enemy population caps and separation behaviour were introduced to prevent excessive crowding. Per-gem XP debug logging was also removed to reduce unnecessary work during gameplay.

**Before metric:** No comparable pre-optimisation Android measurement is currently available.

**After metric:** Selected-frame time of 33.73 ms, with 389.7 MB of Unity memory reported. These figures do not establish a performance improvement by themselves.

**Side effects / verification:** Enemy damage, XP collection, upgrades, victory/defeat and the UI should be checked in the final APK. A repeatable before/after profiling comparison is still required.

**Measurement limitation:** Selected-frame values are not averages or peaks. The missing measurements must be collected separately before they can be reported as completed evidence.
## Controlled HUD comparison

A Unity 6000.6.0f1 Editor benchmark compared the original HUD from commit 4c66fc1 with the revised HUD in the Game scene. It called the level, bars and elapsed-time updates 3,600 times at simulated 30 Hz, with the player level held constant. Across nine alternating trials, the median cumulative time inside those methods was 6.0274 ms for the original implementation and 1.1346 ms for the revision. The benchmark excludes rendering, input, the rest of the game and the cost of advancing the test clock. A matched physical-phone capture is still pending.
