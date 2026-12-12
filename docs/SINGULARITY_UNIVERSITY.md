<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated moniker" width="720" /></a></p>

# Singularity University: experience and evidence

## Purpose

Singularity University is the Learning Center's campus prototype for learning The Singularity Workshop by solving a problem. Its relationship to the larger Singularity City remains provisional until the City source supplies an authoritative place identity and revision.

The Pages home now opens with a silent-first, skippable twenty-five-second prologue over the actual first-person campus. Five beats use restrained CSS framing of the same live WebGPU scene before handing control to the visitor; this is not a world-space camera rail or five separately staged locations. The learner moves with WASD or arrow keys, uses mouse look, slides along building edges when a diagonal path is obstructed, presses E to inspect a nearby place or classroom station, and presses M to open or close the optional campus map. Escape dismisses the topmost open station, lesson, course panel, or map before any underlying campus interaction can fire. The generated cavern SVG remains a separate static Visualize artifact and is no longer used as a stand-in for the campus behind the credits. See the [Pages cinematic brief](PAGES_CINEMATIC.md) and [living campus experience plan](CAMPUS_LIVING_EXPERIENCE.md) for implementation and evidence boundaries.

## A learner's route

```mermaid
flowchart LR
    A["Enter the campus"] --> B["Walk to a workshop"]
    B --> C["Inspect the learning space"]
    C --> D["Enroll as a semantic intent"]
    D --> E["Try a guided problem"]
    E --> F["Inspect the result"]
    F --> G["Follow source links for depth"]
```

The campus currently exposes six problem-led destinations covering behavior and interaction, visual systems, composition, Physics and sound, learning experiences, and debugging evidence. Their implementation depth is intentionally not presented as uniform: the FSM_UserIO route has a Learning-authored orientation with three scored knowledge checks and a handoff to the executable FSM_API Behavior Lab. The Physics route also provides a source-backed acoustic path reader with three interpretation checks, populated from the Physics-generated first-order room-reflection run record. It teaches direct-versus-reflected arrival, the modeled reflecting surface, and the boundary between path metadata and audible output; it does not synthesize a waveform or run a live acoustic simulation. The Visualize route also exposes a live scene-structure instrument with catalog, triangle, and instance counts from the current Learning scene, followed by three checks on geometry reuse, changing instance data, and the requirement for browser/device runtime evidence. These are Learning-scene measurements and interpretation checks, not a Visualize performance benchmark or proof of general renderer capability. The remaining three routes currently provide a problem statement, a challenge, and a link to specialist source material; they do not yet have dedicated in-world lessons, executable checks, or practical completion evidence. Enrollment is a same-tab intent record, not proof of study or mastery.

## City and campus source

The Pages workflow checks out WebPage's `development` branch. It runs `tools/CampusVisualize` against these source files:

- `TheSingularityWorkshop/Workshop/Spatial/SingularityCityCatalog.cs`
- `TheSingularityWorkshop/Workshop/Spatial/SingularityCampusCatalog.cs`

The tool parses catalog IDs, names, positions, sizes, and style hints, then uses Visualize's SVG backend to produce city and campus map artifacts plus JSON. These are used for the optional orientation map and as source-backed layout input.

The main experience is different: the Blazor WebAssembly host loads the generated campus catalog, creates one indexed low-poly mesh through Visualize resource contracts, and submits first-person VisualizerFrames through Visualizer.RenderAsync. The campus host implements Visualize's IVisualizerBackend using the browser's WebGPU API: the mesh is uploaded into GPU buffers by resource revision, while camera and projection data update per frame. The WebGPU pipeline performs indexed drawing with a depth buffer and directional vertex lighting. It does not use Three.js or another scene engine.

This is an executable GPU backend proof connected to Visualize's public frame/resource/backend contracts. The campus scene combines indexed campus geometry with a repeated grove: eighteen tree instances share one reusable tree mesh and camera. The Learning Center adapter and WebGPU shader implement instance-data serialization, revision-based storage-buffer caching, and indexed instanced draw submission using Visualize's instance-resource/count/first-instance fields. The five focused adapter tests passed in workflow [#162](https://github.com/TrentBest/TheSingularityWorkshop.Learning/actions/runs/41724908736), and were rerun successfully in the complete development workflow [#171](https://github.com/TrentBest/TheSingularityWorkshop.Learning/actions/runs/41988374091). Workflow #171 also assembled and deployed the development Pages site successfully. The backend still reports `supportsInstancing: false` pending a real browser/device run of the repeated-geometry campus scene, which submits eighteen tree instances against one reusable mesh. GPU compute, indirect drawing, GPU timer queries, device-loss recovery, and live Renderer horizon scheduling are not implemented. CI compilation, focused tests, and successful Pages deployment do not certify runtime support on a particular browser/device or establish a performance result. The host requires browser WebGPU over HTTPS and reports an explicit message if WebGPU cannot initialize; it does not silently fall back to SVG.

## The boundary between source and experience

The WebPage catalog currently marks `city-university` / University Quarter as a future district. This Learning Center is a browser-based educational prototype inspired by the University vision. Its campus layout is generated from WebPage's campus catalog, but the Learning experience does not establish a canonical City district or prove that the entire Singularity City runtime or a finished university has been composed and deployed.

The campus catalog layout and named places come from WebPage. Student movement, ambient prompts, and the seven looping visitor figures are deterministic Learning-owned presentation; the visitors use shared low-poly geometry and revisioned instance transforms around the plaza. They are not observations of real users, autonomous agents, or a live crowd simulation. The WebGPU campus renderer depth-tests its low-poly surfaces. The optional map remains a generated SVG artifact.

The existing Education page in WebPage describes shared lessons, lesson blocks, teacher overlays, learner workspaces, and question/recognition flows. Those are useful learning-design patterns. They should be cited as concepts from that host, not represented as capabilities of this static Pages prototype.

## FSM_UserIO interaction boundary

First-person campus actions create `SemanticIntent`-shaped records and write them into same-tab `sessionStorage` under `tsw.fsm-userio.trace.v1`. The Learning-owned browser bridge records the action name and a null protocol identifier; it does not invoke the full FSM_UserIO runtime input pipeline. The Behavior Lab reads that session trace and reconstructs semantic intent values for its enrollment display.

The lab's behavior transitions are executed by FSM_API in the .NET host. This is a real FSM_API exercise connected to a Learning-owned browser/session handoff, not proof of end-to-end FSM_UserIO runtime integration. Visualize renders the changing first-person camera frames. The browser session is temporary; there is no account, server-side enrollment, durable course progress, or network submission.

The existing `fsm-userio` campus destination now includes a short guided workbench orientation. Its explicitly scripted guide (ORA) introduces three multiple-choice knowledge checks: distinguish a semantic request from a raw key code, identify the application host as the authority for validation and effects, and distinguish receipt of an intent from permission or execution. Only correct answers write Learning-owned milestone records to the same-tab trace and unlock the existing Behavior Lab; incorrect answers provide a corrective explanation without recording completion. These checks assess orientation-level understanding, not practical mastery. They are authored Learning content, not a live instructor or an FSM_UserIO runtime invocation. The Behavior Lab remains the practical exercise: the learner changes agent inputs, advances the processing group, and observes actual FSM_API state transitions in the .NET host. Its guided field exercise asks the learner to move Sparrow through the guarded `Patrol → Chase → Attack` path. The completion indicator is derived from the live instance's recorded state-entry callbacks for both `Chase` and `Attack`, rather than from a button click or a manually asserted result. Resetting the mission creates fresh instances and clears that run's demonstration evidence.

## Narrative continuity and ownership

Learning owns the pedagogy, course structure, learner checkpoints, and the routes from a lesson into runnable specialist destinations. StoryBuilder owns narrative continuity, world history, and the distinction between established canon, authored propositions, and unresolved questions. The current [StoryBuilder ecosystem story vision](https://github.com/TrentBest/StoryBuilder/blob/development/docs/ECOSYSTEM_STORY_VISION.md) is explicitly a review draft and architectural synthesis; this repository treats it as orientation, not as authority to declare new City places or University canon. City owns authoritative geography and place identity, while specialist repositories remain the source of technical truth and implementation evidence.

The scripted ORA guide in the `fsm-userio` workbench is a Learning-owned instructional voice, not a canonical StoryBuilder character. Any future named instructor, campus history, or in-world institutional lore should be coordinated through StoryBuilder before being presented as shared canon. The FSM Workbench is now a walk-in classroom physically connected to the campus scene. Its room geometry is transformed into the FSM Workbench footprint from WebPage's campus catalog, and its north-facing doorway follows the catalog's north-edge entrance. The classroom floor, walls, board, desks, podium, and scripted instructor figure are part of the same campus mesh submitted through Visualize; the renderer no longer swaps to a separate classroom-only geometry or hard-coded camera when the lesson opens. Campus movement uses explicit walkability rules: the learner can pass through the centered doorway and move within the room, while the side and rear wall envelope remains blocked. Entering the room preserves the same first-person camera and campus coordinates. Press E near one of the four field stations to inspect its focused panel; when inside the room but outside station range, E opens the guided lesson. Escape closes the active station, lesson, course panel, or map in topmost-first order; E and M are ignored while a modal panel is open, preventing hidden campus actions behind the panel. Closing a panel returns control to the same physical position. The room includes four inspectable field stations: the meaning board, semantic-intent console, authority gate, and evidence terminal. Walk close to a station and press E to inspect its Learning-authored explanation; the evidence terminal leads into the three orientation checks, then the live Behavior Lab. These stations teach the interaction boundary but do not invoke FSM_UserIO or create engineering evidence.

This is still a Learning-authored low-poly teaching interior placed using the current campus catalog. It is not a City-authored canonical building interior, does not establish University Quarter as a completed City district, and does not claim a general-purpose collision or building-interior system. The StoryBuilder recommendation for Singularity University as a distributed civic learning institution remains a proposal pending canon review. Learning owns this course and its assessment; StoryBuilder owns shared-world narrative and canon; City remains authoritative for geographic place identity.
## Course design contract and implementation status

Every course is intended to follow the FSM_COS documentation standard and expose seven things: a specific **problem**, the **starting state** and assumptions, the **Workshop path** with package ownership, an action to **try**, an outcome to **observe**, a **checkpoint** that states what is and is not demonstrated, and authoritative links to **go deeper**.

The current campus implementation is deliberately more modest than that full target:

| Route | What exists today | What it does not yet prove |
|---|---|---|
| FSM_UserIO · Meaning before motion | Three scored orientation checks; same-tab semantic-intent trace; handoff to the live FSM_API Behavior Lab | End-to-end FSM_UserIO runtime integration, durable learner progress, or practical mastery from the orientation alone |
| Visualize · Build a world from a model | Problem prompt and source link to Visualize | A dedicated guided modeling exercise or learner-authored render |
| Composition · Compose a capability | Problem prompt and source link to FSM_COS documentation | A runnable composition exercise or verified package handoff |
| Physics · Hear a reflected path | Problem prompt and source link to the Learning trace guide | A learner-controlled acoustic experiment or measured comparison |
| Education · Design a student activity | Problem prompt and source link to WebPage education source | A lesson-authoring workflow or persisted learner activity |
| Debug · Find the first mismatch | Problem prompt and source link to the debugging guide | A guided trace investigation with captured diagnostic evidence |

Course enrollment is a same-tab record of intent. A source link is a route to specialist material, not a completed lesson. The FSM_UserIO orientation records correct answers only, and the Behavior Lab separately demonstrates live FSM_API transitions. Keep those evidence classes distinct in UI, telemetry, and documentation.

For every new route, implementation should add its actual lesson interaction and tests before changing its status or describing it as executable. Do not manufacture evidence by treating a button click, an opened link, or a successful Pages build as learner mastery.

## Next experiments

1. Give Visualize, Composition, Physics, Education, and Debug dedicated problem-to-proof lessons with an observable result and explicit evidence boundary.
2. Extract the six route descriptions into a validated course catalog shared by the campus UI, Capability Atlas, and documentation so route metadata cannot silently drift.
3. Replace the presentation-layer student loops with WebPage's composed city/education runtime only when its host can be safely run in Pages.
4. Keep source-catalog facts, CI-generated artifacts, local presentation simulation, and future direction visibly distinct.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
