# Learning Pages: first contact and campus handoff

## Experience purpose

The Learning Center opens with a silent-first prologue over the actual Singularity University campus. The Blazor/WebGPU world is visible behind the credits, so the visitor sees the environment before taking control. The opening is a threshold into the educational experience, not a generic Workshop trailer or a static illustration standing in for the world.

Five authored beats run for approximately twenty-five seconds:

1. **Arrival:** the campus is already in motion; the visitor sees the same world they will enter.
2. **Purpose:** learning spaces are destinations for problem-led exploration, not a conventional menu.
3. **Composition:** each Workshop domain retains its own responsibility.
4. **Proof:** the live campus scene is identified as the Visualize/WebGPU-backed environment, with the existing device-validation boundary preserved.
5. **Handoff:** the credits clear and the visitor takes control in the same first-person scene.

The iframe is reframed with restrained CSS transforms between beats. This is a presentation crop of one live camera view, not a world-space camera rail or five separately staged locations. **Explore now**, **Skip introduction**, Enter, and Escape provide immediate entry. The Capability Atlas remains reachable during the opening. Replay is available after the opening has been dismissed.

## Implementation and ownership

- `index.html` owns the browser presentation, beat timing, CSS framing, skip/replay controls, reduced-motion behavior, and same-tab arrival trace.
- The campus experience at `demo/?experience=campus` owns the actual first-person world, movement, classroom geometry, ambient visitor presentation, and WebGPU scene submission.
- `tools/ArrivalVisualize` still generates a static cavern SVG artifact for its own source-backed illustration/proof use; it is no longer the visual substitute behind the opening credits.
- The campus and FSM_API Behavior Lab remain Learning-owned experiences. The prologue does not move domain implementation into Learning or StoryBuilder.

The seven visitor figures are deterministic presentation animation, not autonomous agents, real student observations, dialogue characters, or a live crowd simulation. The campus adapter's WebGPU/device limitations remain as documented in [the campus renderer brief](CAMPUS_GPU_RENDERER.md).

## StoryBuilder and FSM_UserIO coordination

The shared visitor grammar follows StoryBuilder's [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) and [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md). StoryBuilder owns shared narrative grammar and continuity; Learning owns campus pedagogy, scene implementation, authored dialogue, and evidence.

FSM_UserIO's [BLACKOUT PROTOCOL](https://github.com/TrentBest/FSM_UserIO/blob/development/docs/demos/blackout-protocol.html) is a reference for its first-person world reveal, mission framing, and persistent player agency. Learning borrows those interaction principles without copying its fiction or claiming that Learning invokes the FSM_UserIO runtime. The Learning bridge continues to record semantic-intent-shaped events in same-tab session storage.

## Classroom direction

The current FSM Workbench is a walk-in classroom with a scripted instructor figure and four inspectable stations. It is not yet a reactive teacher-led lesson. The next increment is an authored classroom episode: an observable demonstration is already underway; the teacher acknowledges the arriving learner; the learner can approach and manipulate a meaningful prop; and the teacher's next line is selected from the actual observed outcome. The first pilot will use the Workbench's existing physical room and handoff to the FSM_API Behavior Lab. A neutral greeting is used unless the host supplies a learner name; no identity is invented.

## Accessibility and visitor control

- The opening is silent by default; no audio plays automatically.
- Skip, Explore now, and Replay remain available.
- Enter and Escape dismiss the sequence.
- Reduced-motion mode removes the timed framing/progression and leaves a direct entry path.
- The Capability Atlas remains reachable without entering the campus.
- The campus itself provides first-person controls and in-world help.
- The arrival trace is optional, same-tab session data shaped like `SemanticIntent`; storage failure never blocks entry.

## Evidence boundaries

A successful Pages build can verify that the opening markup and campus artifact were assembled. It does not verify how the scene looks on every display or certify browser/device WebGPU support. The framing is a CSS crop of one live scene, not a camera path. Classroom teacher behavior described above is planned until the teacher actor and lesson state machine are implemented and tested. Browser/device visual acceptance remains a separate observation.

## Verification and publication

The Pages workflow runs the .NET 10 Visualize generator and asserts that its SVG artifact exists and is non-empty. After assembling root and Blazor HTML documents, it stamps and validates the Jazz Hands signature across every HTML file. The adapter tests, showcase publish, and capability-catalog validator remain separate build steps. Pushes and pull requests assemble and validate artifacts without publishing; deployment requires an explicit `workflow_dispatch` on `development` with `deploy: true`, then uses the pinned CiAi reusable deployer.
