# Singularity University: living campus experience

**Status:** implemented opening pass; episodic campus direction in active development  
**Owner:** Learning (campus, pedagogy, local scenes, interactions)  
**Narrative coordination:** StoryBuilder issue [#26](https://github.com/TrentBest/StoryBuilder/issues/26)  
**Interaction reference:** [FSM_UserIO BLACKOUT PROTOCOL](https://github.com/TrentBest/FSM_UserIO/blob/development/docs/demos/blackout-protocol.html)

## Experience principle

The campus is not a 3D background behind a conventional course website. It is the learning environment. The visitor should discover a subject by seeing an event, approaching the people and instruments involved, and taking part in the work.

The target experience is an episodic campus story:

1. **Opening credits over the actual world.** The campus scene is already running behind the title sequence. The prologue frames the same WebGPU environment the visitor will enter; it no longer substitutes the static cavern SVG for the environment.
2. **A sequence of moments.** Short authored beats direct attention to the campus, its moving visitors, its learning spaces, its distinct domain ownership, and the next action. Camera framing may cut or recompose, but a visual treatment must not imply that an unimplemented scene or event exists.
3. **A seamless handoff.** The title treatment clears and the player retains the same world, position, and first-person controls. The visitor is not moved to a separate mock scene.
4. **Unscripted exploration.** The player may wander, observe the ambient presentation, choose a destination, or enter a classroom. The introduction must never force a prescribed route.
5. **Classroom episodes.** A classroom should be in progress before the learner arrives. The teacher welcomes the learner, introduces the actual subject and current demonstration, then invites the learner to observe, ask, predict, and try.

## First implementation slice

The Pages front door now leaves the Blazor/WebGPU campus visible behind the opening credits. Five 5-second beats introduce the moving campus, problem-led learning spaces, repository ownership, the actual rendered environment, and the handoff. The iframe is reframed with restrained CSS transforms between beats; it is the same live campus scene, not separate cinematic footage or a second renderer.

The opening remains silent-first, skippable, replayable, keyboard dismissible, and reduced-motion aware. It continues to use the same-tab semantic-intent-shaped arrival trace. No new runtime dependency is introduced.

The camera reframing is a presentation crop, not a world-space camera rail or five independently authored locations. The current campus still has seven deterministic looping visitor figures; they are presentation animation, not autonomous students, dialogue agents, or a simulated timetable. The opening does not yet contain an authored teacher-led campus event.

## FSM_UserIO coordination and what we borrow

FSM_UserIO's development experience demonstrates a useful pattern: establish a first-person world, give the visitor a clear mission context, reveal the actual environment, and let interaction with objects change observable state. Its BLACKOUT PROTOCOL opening is especially useful because the player sees the world before the event changes it, and the scene remains interactive rather than becoming a static trailer.

Learning borrows the *experience grammar*, not the military/blackout fiction, domain semantics, implementation, or runtime. Learning owns its campus scene, camera, movement, classroom, lesson mechanics, and technical evidence. FSM_UserIO remains authoritative for its own semantic interaction contracts. The existing Learning bridge still records semantic-intent-shaped session events; it is not a call into the FSM_UserIO runtime pipeline.

## Classroom episode target

The current Workbench is a walk-in classroom with a scripted instructor figure, four inspectable stations, and a guided orientation. That is a useful spatial foundation, but the instructor is not yet a reactive teacher and the lesson still relies too heavily on explanatory panels.

The next classroom increment should be authored as a small, explicit scene state machine:

- **Before arrival:** a repeatable classroom tableau is already underway: teacher at the demonstration, learners/props in defined positions, and a visible subject-specific event.
- **Arrival:** when the player crosses the threshold, the teacher acknowledges them. Use a supplied learner display name only when one is actually available and appropriate; otherwise use a natural neutral greeting. Do not fabricate an identity.
- **Hook:** the teacher explains the question through a visible demonstration and concise dialogue. Dialogue supports the scene; it is not a renamed static explanation panel.
- **Participation:** the learner approaches and pulls the physical lever, records the physical input, makes a prediction, and observes the Learning host's local result.
- **Reflection:** the teacher reacts to the observed result and offers a next challenge. Completion is based on observable interaction/result evidence, not on opening the lesson or clicking a confirmation button.

The first pilot is the FSM Workbench. Its first reactive slice now includes a deterministic episode model, a scripted world-space guide, a visible demonstration instrument, and a physical lever on the central table. The learner closes the lesson panel, walks within the lever's interaction radius, and presses E. The Learning host records a typed physical-input event before it offers the prediction prompt; only then can the learner predict, submit the semantic request, and observe the local host result. Closing the panel does not end the episode while the learner remains inside the room; physically leaving does. The lever and indicator are Learning-owned presentation and state, not actual FSM_UserIO runtime execution or an FSM_API state transition.

## Ownership and provenance

- **StoryBuilder:** shared narrative grammar, episode continuity, canon review, and cross-repository visitor journey.
- **Learning:** campus events, teacher scripts, scene state, course pedagogy, player interaction, assessment, and the Learning Pages artifact.
- **WebPage:** authoritative campus catalog and place identity; a catalog placement does not prove a finished City district.
- **Visualize / Renderer:** scene/resource and rendering contracts within their respective domains. Learning's browser adapter remains Learning-owned.
- **FSM_UserIO:** semantic interaction domain and its own first-person experience. The Learning browser bridge is not a runtime integration.
- **CiAi / Pages workflow:** build, artifact, policy, deployment authorization, and publication evidence.

Every visible moment must be classified as implemented, verified, illustrative, planned, or fictional framing. A moving visitor is not an autonomous agent. A scripted teacher is not a live AI instructor. A generated scene is not proof of browser/device runtime support. A build is not a deployment.

## Acceptance path

1. **Opening:** the live campus is visible behind credits; five beats are legible; skip, replay, keyboard, reduced-motion, narrow viewport, and silent paths work.
2. **World:** the player enters the same scene and can move, look, interact, pause, and leave without an overlay stealing world input.
3. **Classroom:** the room is already visibly active; arrival triggers a contextual greeting; a demonstration changes in response to learner action; the teacher's response is tied to that outcome.
4. **Evidence:** tests cover scene-state transitions, event/intent recording, lesson outcome derivation, and escape/focus behavior. Browser/device visual acceptance is separately observed.
5. **StoryBuilder:** the episode premise, character status, canon boundaries, and destination handoff are coordinated before any recurring named instructor or institutional lore is presented as shared canon.

## FSM Workbench episode: first reactive slice

**Status:** implemented on `development`; CI and browser/device acceptance are tracked separately.

Crossing the FSM Workbench threshold now opens the classroom episode without teleporting the player or replacing the campus scene. The episode is represented by the testable `WorkbenchEpisode` C# model rather than additional presentation booleans. Its deterministic sequence is:

1. **Tableau / welcome:** the episode begins in a repeatable pre-arrival state; doorway entry records arrival and the guide acknowledges the learner.
2. **Hook:** the guide frames the distinction between a physical input and a semantic request.
3. **Physical input and prediction:** the learner closes the panel, approaches the physical lever, presses E within range, and then predicts the host decision.
4. **Participation:** the learner submits `Learning.Workbench.Demo.Apply`.
5. **Host decision and effect:** Learning's own `AcceptIntent` policy validates the request and the Learning component applies a local demonstration-state change.
6. **Reflection / completion:** the guide's response is derived from the returned host outcome. Completion requires both acceptance and an observed applied state; a rejected or unapplied outcome remains incomplete and can be retried.

The guide's world-space pose is derived from the episode stage and rebuilt as revisioned Visualize geometry: tableau, welcome, lever invitation, prediction, and observed-outcome presentation. The authored arm and attention-marker changes are deterministic presentation, not autonomous animation or an AI actor. The episode tests cover arrival, out-of-order events, prediction, accepted and rejected outcomes, invalid evidence, retry, leave/re-entry, and reset. The existing three-question orientation and the live FSM_API Behavior Lab handoff remain separate.

**Visible scene result:** the central classroom instrument is now a separate Visualize geometry resource. It begins as a low amber indicator on the demonstration table; after the Learning host accepts and applies the request, the instrument rises and changes to green. Reset/retry returns it to the inactive form. The prop is rebuilt with a monotonically increasing resource revision and submitted in the same WebGPU frame as the campus scene. This is a Learning-owned presentation of the local demo state, not a world-space teacher animation or an FSM_API/FSM_UserIO runtime action.

**Capability boundary:** the guide remains deterministic and does not use an LLM, does not invoke the FSM_UserIO runtime pipeline, and does not claim that the local Learning demonstration is an FSM_API transition or engineering evidence. The guide has no access to a learner display name, so it uses a neutral greeting.

## Next work

- Replace the remaining static knowledge-check sequence with participation and reflection grounded in actual Behavior Lab evidence where that integration is verified.
- Replace the guide's discrete attention pose with a richer authored performance only after actor ownership and browser/device behavior can be tested.
- Replace the opening's CSS crop sequence with authored world-space camera compositions.
- Add a small catalog of classroom episodes whose subject facts and evidence link to their owning repositories.
