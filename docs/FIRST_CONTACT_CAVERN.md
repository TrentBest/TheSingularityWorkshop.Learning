<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop" width="720" /></a></p>

# First contact: the torch, the passage, the handoff

**Purpose:** introduce Singularity University as a place to enter, then hand the visitor to its first-person campus.

## What the visitor sees

1. The Pages root loads the campus experience underneath a full-screen arrival overlay.
2. A static torch-lit passage illustration is revealed with five timed caption beats: arrival, learning purpose, domain composition, a source-backed illustration/proof boundary, and handoff.
3. The visitor can choose **Explore now** or **Skip introduction** immediately. Enter and Escape also dismiss the opening.
4. The Capability Atlas remains reachable during the opening. After dismissal, **Replay arrival** becomes available.
5. The overlay hands control to the existing Blazor WebAssembly campus at `./demo/?experience=campus`.

The sequence is approximately twenty seconds when motion is enabled. It is silent by default: there is no narration, music, or sound effect in this implementation. With `prefers-reduced-motion: reduce`, the timed camera-style presentation and automatic progression are disabled; the visitor can still enter immediately.

## How the scene is produced

The geometry is authored by the C# program in `tools/ArrivalVisualize`, which references the real [TheSingularityWorkshop.Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize) project. The Pages workflow runs that generator and packages its output as `data/arrival-scene.svg`.

The generator submits Visualizer geometry to Visualize's CPU-side static SVG backend. The browser applies CSS zoom/pan presentation to that image. This is not a live 3D cavern, a true camera turn, a GPU rendering session, a Physics simulation, or output from Renderer. The flame silhouette is authored presentation geometry.

## Interaction and evidence boundary

The root page stores only a short, optional same-tab trace under `tsw.fsm-userio.trace.v1`, using SemanticIntent-shaped records for arrival completion, skipping, and replay. Storage failure does not block entry. This is a Learning-owned browser presentation adapter; it does not invoke the FSM_UserIO runtime pipeline, authorize an action, or prove lesson completion.

The campus that appears after handoff is a separate Blazor/WebGPU experience with its own controls, session interactions, course content, and documented limitations. The arrival overlay does not claim those capabilities are active before the handoff.

The acoustic reflection experiment is a separate Physics-backed learning exhibit, not an interactive feature of this arrival overlay. Its source model, generated run record, browser cue, and evidence limits are documented in [Trace to trajectory](TRACE_TO_TRAJECTORY.md).

## Ownership and coordination

- **Learning** owns this university introduction, its course progression, the campus experience, and the educational claims made here.
- **Visualize** owns the visualization API and SVG backend used by the build-time generator.
- **StoryBuilder** owns shared narrative continuity and cross-repository cinematic conventions. Learning follows the [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) without adding a runtime dependency.
- **Physics**, **FSM_UserIO**, and other specialist repositories remain authoritative for their own technical implementations. This page links to their work; it does not duplicate or claim ownership of it.

For the exact five-beat sequence, reduced-motion behavior, build integration, and verification expectations, see the [Pages cinematic brief](PAGES_CINEMATIC.md).

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
