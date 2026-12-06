# Arcane Survivor | Development reflection

Jer Power · Mobile Game Development · CA3

**Author review draft.** AI helped reconstruct this account from Jer's design requests, the repository, recorded tests and assessor feedback. The recommendation about what to cut is proposed for Jer's review. Measurements below identify the environment in which they were obtained.

## What survived the vertical slice

At CA2 a player could already move with a floating stick, fight enemies, collect experience, pick weapons and reach a victory screen. That mattered because it gave me a complete run to improve. The assessor could follow the loop from the video. The problem appeared when the run ended. A player who returned to the menu took nothing forward. Experience made the current character stronger, yet the next run started from the same place. The assessor also found that the README described PlayerPrefs even though the submitted code never called it. A named technology in a handout or a README tells a marker very little unless they can trigger its behaviour in the build.

For CA3 I wanted two different reasons to return. A player interrupted halfway through an encounter should be able to finish it later. A player who has already won should have something new to try. Those requirements sound similar on a feature list but describe different moments in play. They led to a resumable encounter, persistent victory rewards and an Endless mode unlocked by an Arena victory. I would demonstrate these separately. Restoring the same wave shows continuity. Starting another run with a benefit earned earlier shows progression. Both address the CA2 feedback, and each can fail while the other still works.

## Decisions that changed the run

On 2 December the enemy roster gave the player a reason to change direction. A small yellow slinger can threaten from a distance and the player can destroy its shard. A slower red warden arrives at each minute boundary. Killing it grants a level while preserving banked experience. The timer therefore has a visible consequence. Reaching three minutes opens the last encounter, and defeating all three wardens earns victory. That distinction is important in a recording. If the demonstration ends when the timer reaches zero, it misses the action the final build asks of the player.

I questioned the value of a second circular attack when Pulse already cleared space around the knight. The directional attack that became Rift Lance gives the player a reason to care which side an enemy occupies. Orbit has a different purpose. Successive upgrades put more blades around the knight, up to six. That limit gives the player a clear visual indication of progression and keeps the screen readable. A faster Magic Bolt and an improved Pulse offer different payoffs. In a short demo I would show an Orbit choice and several seconds of combat after it. Seeing the extra blade complete a circuit explains the upgrade more quickly than reading a card aloud.

Across the first four consented sessions, all three people raised movement at least once. One found the stick too sensitive and another described it as slightly unresponsive. Those are different experiences. Simply speeding the knight up could help one player and frustrate another. I would test a small correction near a gem, a full-speed turn and a deliberate stop on each phone. Upgrade feedback was mixed too. One person wanted a stronger payoff, while another liked the upgrades. Showing the selected rank and the extra blade gives both players something concrete to judge. The returning tester also liked the enemy variety. A separate comment about enemy health remains open: a red flash shows a hit landed, while a player deciding whether to stay near a warden needs to know how much danger is left (Power, 2026d).

## Saving the encounter that the player remembers

My request for Save & Quit was specific about its destination. It should take the player to the start menu, where Continue makes the saved run visible. That changes the acceptance test. Writing a file successfully proves little if the menu offers only a new game. A screenshot of Continue is useful but still leaves a question. What happens after the process is gone and the player taps it tomorrow? The emulator check took that second step. After a cold restart Continue opened the arena and the run counter still read one.

Restoring health and time alone would allow a subtle exploit. A player could save while surrounded and return to an empty arena. The checkpoint therefore has to remember the enemies that are still alive, including the warden, and how many bosses have already spawned. Even a small amount of remaining protection after a hit matters. Losing it during the transition could punish a player who resumes beside an enemy. Persisting these details makes resume feel like the same encounter. It also increases the number of things that can go wrong, which is why I would keep a crowded save as a regression case alongside a simple early-game save.

Victory has the opposite requirement. It must clear the checkpoint and pay out once. A repeated callback should never create another reward for the same completed run. An editor check invoked victory twice and recorded five sigils once. A second process read the five sigils and applied five extra starting health. Separating the two processes made this a stronger test than watching a number increase on screen. The result supports persistence for that path. The final Android package still needs its own install, play, interruption and relaunch checks because its package identity and stored data belong to a different installation.

## Making the horde readable and measuring the cost

The enemy change started with a play problem. If every demon follows the same direct path, several threats collapse into one clump. Clearing a clump can take time without asking the player to make another decision. I asked for enemies to spread out and surround the knight. A red hit flash on both sides makes it easier to see a successful attack in that crowd. Sliding gems and the magnet give the player a second reason to move through a gap. A gem that travels to the knight also makes the collection distance legible in a way that silently increasing the pickup radius cannot.

A repeatable spacing test placed sixteen demons on one side of a stationary knight. Across fifty samples the mean number of close pairs fell from 15.08 to 6.82. The revised formation occupied an average of 6.48 of eight sectors around the knight. Those figures directly address the clumping complaint. They cannot tell me whether a human player enjoys the resulting pressure. In a follow-up I would watch whether a moving player can recognise a gap before it closes, particularly while a slinger is firing. Surrounding a stationary target is a useful fixture, but a game balanced solely against that fixture could leave a moving player too little room.

A separate cost problem arose because the steering calculation repeatedly read positions. Caching each rigidbody position for the current physics tick reduced median elapsed time from 163.6 to 44.6 milliseconds across 44,000 enemy updates in the Windows benchmark. Each version had six samples. The aggregate squared steering outputs agreed within 0.0001 (Power, 2026a). Checking the result alongside the timing matters. A calculation that does less work because it quietly drops neighbours could look impressively fast and still break the behaviour the change was meant to preserve.

The S23 Ultra gave a different view of that change. Short opening captures from the 0.7.0 and 0.8.0 playtests each supplied 316 presentation intervals. Their p99 values rounded to 33.349 and 33.348 milliseconds (Power, 2026b). A player should not be promised a visible frame-rate gain from that difference. The desktop test isolated one calculation, whereas the handset presented complete frames close to a thirty-frame-per-second cadence. The November Unity capture also included a substantial wait for its frame target. A better next comparison would hold enemy count and settings constant in a late encounter, repeat each run and collect allocations alongside frame timing.

## Where AI assistance needed judgment

AI assisted with implementation, test scaffolding and organising the evidence. My design requests constrained what counted as a good answer. A useful example was a bolt that appeared to miss. My request left open either changing the enemy hitbox or making the bolt quicker. Enlarging a shared hitbox would also affect other attacks. The implemented change instead swept the bolt along its travelled path and led moving demons (Power, 2026c). Faster motion alone can make a discrete overlap test less reliable because the projectile travels farther between checks. Reviewing the interaction between movement and collision made the proposed fix more specific than simply increasing a speed value.

I would also change how I use AI to produce assessment material. At CA2 the journal still carried template placeholders, and documentation described behaviour the submitted code did not provide. For this account the source of a claim matters as much as its wording. The repository can show that a pooling implementation exists. A reuse test can show that an inactive projectile returns from the pool. A measured phone capture is needed to establish the allocation cost during play. A single participant can report an awkward joystick. Only that participant can say whether it felt better after the change. Drafting assistance should preserve those distinctions even when a smoother story would be easier to write.

## What I would cut and carry forward

With another sprint of the same length, my proposed cut would be to defer Endless until the standard Arena had a signed candidate and a complete handset evidence set. Endless answers a real design question about replay value. It also introduces extra scaling, an unlock condition and another state to test after a restart. Protecting the first three minutes would leave time for repeated device measurements and more independent testers. I would keep the warden, visible upgrade payoff and resumable run. Together they give a player a reason to move, a reason to choose and a reason to return.

The final clinic asked us to demonstrate the signed build, explain the code and support our claims with evidence (De Francesco, 2026). The final release should let another person repeat that experience without help from my machine. My practical lesson from CA2 is to check the actual distribution route. I would open the tagged release signed out, download its APK and videos, then follow its documentation as a new player. A document in a working directory cannot help someone who only receives a ZIP without it. The same applies to the journal and the profiler results. Evidence earns its place when the reader can find it, understand the test conditions and decide for themselves how far the result holds.

## References

De Francesco, G. (2026) *Mobile Game Development, Week 12 final rehearsal and showcase*. SETU Teams, 30 November and 2 December. Module access required.

Power, J. (2026a) *Arcane Survivor: playtest follow-up*. Project test records, 1–5 December. [Methods, measurements and run conditions](../QA/playtest-follow-up.md).

Power, J. (2026b) *Arcane Survivor: performance evidence*. [Physical-device and desktop results](../QA/performance.md).

Power, J. (2026c) *Mobile-Game*. [Checkpoint fixes](https://github.com/Jer-Power1/Mobile-Game/commit/7a9721a), [crowd and pickup changes](https://github.com/Jer-Power1/Mobile-Game/commit/d2aa2c9), [bolt collision](https://github.com/Jer-Power1/Mobile-Game/commit/1dc5aed) and [Endless](https://github.com/Jer-Power1/Mobile-Game/commit/9b69d04).

Power, J. (2026d) *Arcane Survivor playtest feedback*. [Ten anonymised responses and development decisions](../QA/survey.md).
