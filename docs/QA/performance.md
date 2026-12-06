# Performance evidence
## Samsung Galaxy S23 Ultra, Android 16
On 15 November the Unity capture contained 2,000 positive frame durations. Mean frame time was 33.318 ms. The nearest-rank p99 was 34.243 ms (observation 1,980 after sorting). Mean GC allocation was 390.03 bytes/frame. Peak Unity used memory was 392.70 MiB. The selected frame included 28.11 ms waiting for the frame target, so attributing its full duration to enemy AI would overstate the cost. The installed APK version was not independently recorded. [Capture method and limitations](../CA2/Performance_Baseline.md)

## Repeatable before/after measurement on Windows
Unity 6000.6.0f1 ran 2,000 steering ticks for 22 enemies at fixed spacing. Six samples per version produced medians of 163.6 ms in 0.7.0 and 44.6 ms in 0.8.0 per 44,000 enemy updates. Reading each rigidbody position once per tick reduced this calculation by 72.7%. The calculation excludes rendering, audio and the remainder of the frame. A separate 16-demon test measured close pairs dropping from 15.08 to 6.82 after flanking was introduced. That result describes spacing. [Methods and individual samples](playtest-follow-up.md)

## Handset comparison, 5 December

The same Galaxy S23 Ultra (SM-S918B, Android 16) ran the ARM64 playtest APKs in sequence. Each was force-stopped, installed using the separate playtest ID, launched, and given the same opening tap. Nine overlapping SurfaceFlinger latency snapshots from the Unity SurfaceView were deduplicated by actual presentation timestamp. Adjacent timestamps gave the following intervals. p99 uses nearest rank. The history includes frames that precede the first poll, and random spawns were unrestricted.

| Playtest | Intervals | Mean interval | p99 interval |
|---|---:|---:|---:|
| 0.7.0 | 316 | 33.438 ms | 33.349 ms |
| 0.8.0 | 316 | 33.545 ms | 33.348 ms |

The difference in p99 was about one microsecond. This short opening measured essentially the same presentation cadence. It does not isolate the steering change or measure Unity CPU time, GC or thermal headroom. The two p99 values resemble the 30 FPS frame budget. Longer outliers can raise the mean above p99. [Raw presentation intervals](../CA3/handset/opening-frame-intervals.csv)

## Perfetto on the S23 Ultra

A separate 19.98-second scheduler, frequency and graphics trace covered playtest 0.10.0 during the opening arena. Perfetto Trace Processor summed positive scheduled slices by game thread. The main Unity thread received 2,187.91 ms across 1,951 slices. The graphics worker received 1,650.47 ms across 3,011 slices. These are CPU execution times accumulated over the trace. A thread can also wait between slices. The image plots the quarter-second window beginning five seconds into the trace. The original system-wide trace is retained privately.

![Unity thread scheduling in Perfetto](../CA3/handset/perfetto-game-threads.png)

[Thread totals](../CA3/handset/game-scheduling.csv) · [Plot data](../CA3/handset/trace-window.csv)

## Ten-minute arena rehearsal

The repeat ran 601.1 seconds in the 0.10.0 playtest on the USB-connected S23 Ultra. The test alternated movement and Pulse inputs. Captures show the opening wave, then the encounter with surviving wardens. The app was in the foreground at each sample. An earlier interrupted run was excluded. Battery temperature started at 23.7 °C and ended at 24.7 °C (range 23.7–24.7 °C). Android reported thermal status 0 across 22 readings. Battery temperature is measured by the battery sensor. The Android status is system-wide and was sampled roughly every thirty seconds. This build predates the named Balanced mode and the later quality tiers.

The on-screen overlay read 30 FPS and 33.3 ms average at all three checkpoints. Its short-window worst frame was 33.4, 33.4 and 33.3 ms. The Unity allocated-memory counter read 167, 175 and 176 MiB respectively. These three snapshots cannot establish a ten-minute p99 or a memory leak.

[Start](../CA3/handset/soak-0.jpg) · [Five minutes](../CA3/handset/soak-300.jpg) · [Ten minutes](../CA3/handset/soak-600.jpg) · [Thermal samples](../CA3/handset/soak-temperature.csv)

## Final candidate comparison still required
Use the same handset, scene, frame target, render settings and comparable encounter for both captures. Record build identifiers, exact timestamps, ambient conditions and capture settings. Report mean and nearest-rank p99, GC bytes/frame and peak memory for both runs. If profiler attachment needs a development build, identify the instrumented build separately from the release APK. Run a 10-minute Balanced soak with overlay images at 0, 5 and 10 minutes. Include thermal level and observed changes, Perfetto frame scheduling, an AGI screenshot and slow-motion touch-to-visible frame count. Record Home/return recovery and audio. The existing measurements concern earlier playtests. The final APK still needs a comparable late-wave capture, GC measurement, AGI evidence and an input-latency measurement.

## Quality controls on the signed candidate

On the Android 17 emulator, Auto selected Mid. Balanced requested 30 FPS at scale 0.90. Low kept a 30 FPS target at 0.75 scale in both modes. Mid and High requested 60 FPS at 0.80 scale when High FPS was selected. Returning to Auto and Balanced restored Mid, 30 FPS and scale 0.90. These values verify the requested settings, rather than achieved frame rate. [Telemetry](../CA3/signed-emulator/mode-results.txt) · [Low](../CA3/signed-emulator/low-highfps.jpg) · [Mid](../CA3/signed-emulator/mid-highfps.jpg) · [High](../CA3/signed-emulator/high-highfps.jpg)

## Signed joystick builds on the Galaxy S23 Ultra

The same S23 Ultra ran eight short scripted drags in the opening arena on each official APK. SurfaceFlinger actual presentation times from the game surface were deduplicated; adjacent timestamps after the pre-test cutoff gave frame intervals. Both runs used the same input sequence. Enemy spawns were random. These numbers measure screen presentation cadence during steering. Pointer-to-display latency and player preference need separate tests.

| Build | Intervals | Mean (ms) | Nearest-rank p99 (ms) |
|---|---:|---:|---:|
| [0.11.0](../CA3/handset/movement-0.11.1/0.11.0-frames.csv) | 272 | 33.334 | 33.348 |
| [0.11.1](../CA3/handset/movement-0.11.1/0.11.1-frames.csv) | 252 | 33.333 | 33.345 |

Both builds presented at roughly the 30 FPS budget during these samples. The joystick revision changes thumb response; these measurements provide no evidence of a meaningful frame-pacing difference.

## Balanced mode on the signed movement build

On 6 December the S23 Ultra selected High device quality, a 30 FPS Balanced target and 1.00 render scale. Across ten samples from 0 to 271.2 seconds, battery temperature rose from 32.1 to 32.4 °C. Android reported thermal status 0 at every sample. The last screenshot shows Victory and a five-sigil reward. The test stopped before the five- and ten-minute checkpoints. The separate ten-minute run above used 0.10.0.

Beginning around the 121.5-second sample, a capture on 0.11.1 yielded 605 frame intervals, 33.332 ms mean and 33.347 ms p99. Android reported 651,225 KiB proportional set size and 732,692 KiB resident set size in a process-memory snapshot. Those counters include allocations outside Unity. No per-frame GC or touch-to-display latency was measured in this pass.

[Thermal samples](../CA3/handset/movement-0.11.1/balanced-samples.csv) · [Presentation intervals](../CA3/handset/movement-0.11.1/late-frame-intervals.csv) · [Victory on the signed build](../CA3/handset/movement-0.11.1/victory.jpg)
