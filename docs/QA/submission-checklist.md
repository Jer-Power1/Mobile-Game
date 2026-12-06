# Arcane Survivor CA3 submission checklist

Jer Power · mobile game development · checked 5 December 2026

Week 12 Lab B gives Sunday 6 December 2026 at 23:59. Verify the posted time in the CA3 Moodle assignment. Each box below stays open until the exact final artifact or handset result is verified.

## Final build and phone evidence

- [x] Produce the final release-signed IL2CPP ARM64 APK in `Builds/Final/`. Use the release key and a version code above previously installed builds. Disable Development Build, script debugging and profiler autoconnect. Keep keys and passwords outside Git and the submission.
- [ ] Check the adaptive launcher icon, target API, merged permissions and matching privacy statement. About / Build Info must identify the title, version, device and build. Verify Android Back navigation, Home/background, return and safe touch targets. Review the existing “Save & Quit” label against the lecturer's no-Quit-button guidance. Its action returns to the menu.
- [ ] Clean-install the exact APK on a phone, play a session and open About. Verify that About matches the installed package version. Capture `final-playthrough.mp4`, at most 90 seconds, on this build. Show the loop, Home, return, About and Back.

## QA evidence and performance

- [ ] `docs/QA/test-plan.md` records device, build, conditions, expected and observed results. Cover cold/warm start, offline, rotation, battery saver, low RAM where testable, Home/return, notifications, screen lock and interruptions. Verify state, audio and single timers after resume.
- [ ] `docs/QA/performance.md` reports comparable handset measurements before and after a named change. Include target frame rate, mean and p99 frame time, memory, GC per frame, thermal response, touch-to-visible latency in frames and resume results. Run the 10-minute Balanced soak; capture the overlay at 0, 5 and 10 minutes. Include Perfetto and AGI screenshots or links under `docs/CA3/`. Record device, settings, encounter and build so the comparison can be repeated.
- [ ] `docs/QA/bugs.md` ranks issues by severity and records reproduction, resolution, retest and outstanding workarounds. A blocker caps prototype marks.
- [ ] `docs/QA/survey.md` and the raw survey CSV support at least ten genuine responses. Distil three to five insights and link each to a change or reasoned decision. Remove identifying information before publishing publicly.
- [ ] `docs/QA/release-checklist.md` records the eight Week 12 release checks and their results. Complete this submission checklist separately.

## Journal, slides and recordings

- [ ] `docs/Journal/` contains a 1,500–2,000-word reflection. Include a decision timeline, pivots or cuts, one or two technical deep dives, before/after performance measurements, AI use and corrections, and Harvard references. Use Jer's actual experience and distinguish desktop, emulator and phone evidence.
- [x] `docs/Slides/` contains five to six slides exported to PDF. Cover pitch and intended feeling, loop diagram, polished content, performance and thermals, hard problems, lessons and what to cut earlier.
- [ ] Record a narrated MP4 showcase. Start phone footage by 1:30. Show an upgrade paying off, Home/return and About. Show pooling and device tiers with evidence, p99 before/after, soak, trace and thermal overlay. The Dec 2 lecture adds a code walkthrough explaining architecture, decisions and a difficult fix. Aim for about ten minutes for slides and gameplay and keep the entire showcase within twenty. Inspect playback and audio from start to finish.
- [ ] Check root README build steps, target devices and controls, plus `docs/privacy-statement.md`. Ensure links work from the release tag.

## Hand-in

- [ ] Route 1: upload one complete ZIP to Moodle if it fits the assignment limit. Route 2: keep build binaries out of Git history, commit final documentation and publish a public GitHub Release tagged exactly `v1.0-CA3`. Attach the final signed APK, short capture and narrated showcase. Open the release signed out and test all three downloads.
- [ ] For Route 2 put the release-page URL in plain text, e.g. `CA3-link.txt`, and upload that file to Moodle. Verify Moodle records the submission before the deadline.

## Evidence already available and gaps

The public 0.10.0 playtest contains an APK and source ZIP. It uses the test package and certificate. A separately named 0.9.0 release APK is present locally; its filename alone does not establish signing or equivalence to 0.10.0. The existing CA2 phone baseline, desktop before/after crowd benchmark, emulator save/resume checks and automated combat checks can support the report when labelled accurately. The tracked response workbook has two worksheet rows including the header. Look for the latest Forms export before concluding how many responses exist. The final-named QA pack, journal, slide PDF, videos and final tag were not in the tracked project during this review.

## Source trail

Teams > Mobile Game Development Online Lecture > Recap. Nov 23 covers p99 after heat, input latency and reliable resume. Nov 25 showed no transcript; its shared deck concerns fixes, retests and the QA pack. Nov 30 covers final signed-build rehearsal. Dec 2 covers the showcase, code walkthrough, AI disclosure and Harvard citations. The Dec 2 chat attachment W12-LabB-LabSheet.md gives the marking split, routes, files and short capture. The Week 7B and Week 9A downloaded lab sheets give the soak and device-tier procedures. This audit used CA3-specific recording excerpts and course materials.

## Preparation update

The QA dossier, anonymised response CSV, [journal draft](../Journal/reflective-journal-draft.md), [six-slide PDF](../Slides/Arcane-Survivor-CA3.pdf) and [recording guide](../Slides/recording-notes.md) are now present. New handset measurements are in [performance.md](performance.md). The author should review the personal judgments in the journal. The updated survey contains four consented sessions from three people.

Signed 0.11.1 candidate is built and its certificate matches the installed 0.9.0. See [release rehearsal](release-checklist.md) for the verified digest and manifest.

## Marking rubric audit

| Criterion | Weight | Evidence a marker can inspect | Remaining evidence |
|---|---:|---|---|
| Playable prototype | 40% | Signed ARM64 APK, three wardens, persistence, Endless unlock, six-blade Orbit, audio and visual feedback. [Combat and restart tests](playtest-follow-up.md) | Signed handset gameplay, controls and Home/save return were verified. Show an upgrade payoff and a warden in the narrated showcase. |
| Performance and device readiness | 20% | [Frame samples, crowd benchmark, Perfetto and ten-minute S23 Ultra soak](performance.md). The two opening phone p99 results were nearly identical. | Signed-build Balanced soak, matched late-wave capture with GC, touch latency and AGI evidence. |
| QA and player feedback | 15% | [Test matrix](test-plan.md), [severity and retest register](bugs.md), [release checks](release-checklist.md), [survey findings](survey.md) and anonymised CSV. | Four genuine responses from three people are available against ten required. Additional participant feedback and a retest of the subjective changes are outstanding. |
| Reflective journal | 15% | [Reflective journal](../Journal/reflective-journal-draft.md), covering design choices, checkpoint and steering decisions, measurements, AI assistance and references. | Jer should verify the first-person account and the proposed decision to defer Endless before submitting. |
| Showcase and presentation | 10% | [Six-slide PDF](../Slides/Arcane-Survivor-CA3.pdf) and [timed recording guide](../Slides/recording-notes.md). | The separate 32.93-second signed-build handset recording is complete. Narrated showcase with early phone footage and a code walkthrough remains. |

Before hand-in, test the exact download as a marker. For the GitHub route, open the public release signed out, check the APK and both videos, then submit the release link through Moodle.
