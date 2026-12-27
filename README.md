<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop" width="720" /></a></p>

# ✳️ Singularity University

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.Learning/actions/workflows/sith-policy.yml)

## Branch policy

This repository follows the two-branch Sith policy:

- **`development`** is the active integration branch for current source, dependency integration, builds, tests, and documentation.
- **`master`** is the release-aligned branch and preserves the last published/released state. It is not the place for ongoing development work.

Keep routine changes on `development`. Promotion to `master`, package publication, and external releases are separate governed actions. Site deployment, where configured, follows this repository's explicit workflow and does not change the roles of the two branches.

**Learn the Workshop by living in the problem.** The Learning Center is a browser-based university prototype set inside the vision of Singularity City. Enter through a silent-first, skippable cinematic arrival, then explore a full-screen, first-person campus. Walk its low-poly quad with horizontal and vertical mouse-look, pass building corners with wall-sliding movement, watch seven ambient visitors circulate around the plaza, find a workshop door, inspect a course, and enroll without leaving the scene. The opening credits now play over the actual live campus rather than substituting a static SVG scene; the same first-person world remains underneath the title sequence. The [Pages cinematic brief](docs/PAGES_CINEMATIC.md) records what is implemented, and the [living campus experience plan](docs/CAMPUS_LIVING_EXPERIENCE.md) records the implemented classroom episode and its next acceptance steps. The FSM Workbench includes a physically connected, walk-in classroom with a scripted world-space guide, four inspectable stations, and a deterministic reactive episode. Before arrival, the guide attends to the demonstration instrument; on arrival, the guide welcomes the learner. During the episode, the guide points toward the lever, changes pose for the prediction, and presents the observed outcome. The learner closes the lesson panel, walks to the physical Workbench lever, and presses E within range before making a prediction. The lever records a typed Learning-owned physical-input event, and the instrument visibly changes from an amber inactive marker to a raised green indicator when the Learning host applies the learner's semantic request. Both are Learning-owned scene geometry, not an FSM_API transition or FSM_UserIO runtime integration.

🧭 **[Enter Singularity University →](https://trentbest.github.io/TheSingularityWorkshop.Learning/)** · [Explore the interactive Capability Atlas →](https://trentbest.github.io/TheSingularityWorkshop.Learning/capabilities.html)

## Test the campus on your devices

Use the hosted campus link below on either device:

- **Desktop:** [Open the campus experience](https://trentbest.github.io/TheSingularityWorkshop.Learning/)
- **Phone:** [Open the campus experience](https://trentbest.github.io/TheSingularityWorkshop.Learning/) in your mobile browser; rotate to landscape for the widest view.

For the WebGPU renderer proof, use a browser/device with WebGPU enabled. On desktop, Chrome or Edge is the recommended first check. On a phone, use a current browser that exposes WebGPU on that device; availability depends on the phone, operating system, and browser. If the experience loads but the campus does not render, report the device model, OS, browser/version, and any on-screen error.

**Build and publication:** pushes to `development` and pull requests build, validate, and assemble the site without publishing. Publication requires a deliberate `workflow_dispatch` on `development` with `deploy: true`; the reusable CiAi workflow performs the deployment only after that authorization. `master` is not deployed automatically. The hosted campus is the active development test surface; browser/device validation of the eighteen-tree instancing proof is still required.

## Start with a problem

**Teaching with less friction:** [The Teacher's Workshop](docs/TEACHERS_WORKSHOP.md) is a teacher-first tutorial series for turning recurring classroom tasks into reusable lessons, interactive practice, accessible activities, and evidence-informed improvement. The no-code starting point is the [Teacher Task Brief](docs/TEACHER_TASK_BRIEF.md). Advanced technical routes are optional, and the series labels current capabilities and future integrations honestly.

**Bring a creative idea:** artists, storytellers, designers, musicians, researchers, and students can explore how the Workshop's visual, interactive, simulation, and narrative capabilities might express a subject in a new way. Start with the [Creative Experience Brief](docs/CREATIVE_EXPERIENCE_BRIEF.md) to shape an idea before choosing tools; learn the technology as far as the work requires.

The six campus destinations are problem-led entry points, not six equally complete interactive courses. The FSM_UserIO route includes an in-world orientation, three knowledge checks, and a handoff to the runnable FSM_API Behavior Lab. The Physics route includes a source-backed acoustic path reader with three interpretation checks; it analyzes the Physics-generated run record but does not synthesize audio or run a live simulation. The Visualize route now includes a live scene-structure instrument with three checks covering shared geometry, instance revisions, and the browser/device evidence boundary. The remaining three routes introduce a concrete problem and link to specialist source material; their dedicated guided exercises and practical checkpoints remain planned work. The University labels orientation, source study, and executable evidence separately rather than implying that a link or enrollment proves mastery.

Campus movement, course enrollment, and guided-lesson knowledge-check results are recorded by a Learning-owned browser/session bridge as semantic-intent-shaped events. The three `fsm-userio` orientation questions distinguish semantic meaning from raw input, host authority from UI events, and a request from permission or execution; only correct answers record completion. This is not an invocation of the FSM_UserIO runtime input pipeline or proof of practical mastery. The workbench hands the learner to the Behavior Lab, where the .NET host executes real FSM_API transitions. Enrollment and orientation evidence remain in the current browser tab; there is no persistent student account.

## A living campus, with clear evidence

The Pages build checks out WebPage and generates city/campus references from its actual catalogs. In the first-person experience, the Blazor host submits VisualizerFrames through Visualize's Visualizer.RenderAsync API to a browser WebGPU backend. The adapter uploads geometry and instance data by resource revision; the repeated grove uses eighteen instances of one reusable tree mesh, submitted through indexed instanced draws with depth testing as the learner moves. Focused CI tests and successful Pages deployment verify the build and adapter logic, not browser/device runtime support: `supportsInstancing` remains disabled until that campus scene is verified on real browser/device hardware. The city catalog marks University Quarter as future, so the campus remains a learning prototype based on source-backed places, not a claim that Singularity City is fully composed. For the GPU backend's data flow, evidence, and current limitations, see the [Campus WebGPU proof](docs/CAMPUS_GPU_RENDERER.md) and [University experience notes](docs/SINGULARITY_UNIVERSITY.md).

## Learn by solving

```mermaid
flowchart LR
    A["01 · Notice a problem"] --> B["02 · Model it"]
    B --> C["03 · Build one change"]
    C --> D["04 · Run the system"]
    D --> E["05 · Inspect the result"]
    E --> F["06 · Explain the evidence"]
```

This is the learning progression used by the center, not a claim about the architecture of a Workshop runtime.

## Enter a real lab

🧪 **[Launch the FSM_API Behavior Lab →](https://trentbest.github.io/TheSingularityWorkshop.Learning/demo/)** — complete the guided Sparrow exercise by moving a live instance through `Patrol → Chase → Attack`, then inspect its state-entry and transition evidence. The challenge is driven by the actual FSM_API instance and processing-group ticks, not a simulated result. The campus handoff remains a Learning-owned semantic-intent teaching bridge, not an invocation of the FSM_UserIO runtime input pipeline. Follow the [worked problem from model to proof](docs/PROBLEM_TO_PROOF.md), browse the [technology atlas](docs/TECHNOLOGY_ATLAS.md), explore the [Frontier Lab](https://trentbest.github.io/TheSingularityWorkshop.Learning/frontier.html), or inspect the [interactive Capability Atlas](https://trentbest.github.io/TheSingularityWorkshop.Learning/capabilities.html) for package ownership, examples, source/tests, and evidence boundaries.

## Standards and sources

Learning pages teach by solving a problem and link to project repositories for deeper API and implementation reading. Documentation follows the [FSM_COS documentation standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/master/DOCUMENTATION_STANDARD.md).

- [Learning plans](docs/plans/INDEX.md)
- [Interactive Capability Atlas](capabilities.html) — live package map with implementation status and evidence links.
- [Functional map](docs/FUNCTIONAL_MAP.md)
- [Learning journey](docs/LEARNING_JOURNEY.md)
- [FSM_API source](https://github.com/TrentBest/FSM_API)
- [FSM_UserIO source](https://github.com/TrentBest/FSM_UserIO)
- [WebPage city and campus source](https://github.com/TrentBest/WebPage/tree/development)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
