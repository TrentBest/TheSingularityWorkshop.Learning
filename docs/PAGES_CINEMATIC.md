# Learning Pages: first contact and campus handoff

## Experience purpose

The Learning Center opens with a short, silent-first cinematic introduction to Singularity University. It is a threshold into the educational experience, not a substitute for the campus or a generic Workshop trailer.

The visitor sees the Learning identity, a narrow cavern passage, and five short narrative beats:

1. **Arrival:** the Workshop is a place to enter, not only read about.
2. **Purpose:** learning begins with a real question or problem.
3. **Composition:** follow capabilities to their owning repositories and keep their responsibilities distinct.
4. **Proof:** inspect the Visualize-generated SVG artifact, clearly labelled as static CPU/SVG output rather than live 3D.
5. **Handoff:** the visitor takes control, explores the campus, finds a workshop, and tries a lesson.

The sequence runs for approximately twenty seconds. **Explore now**, **Skip introduction**, Enter, and Escape provide immediate entry. The Capability Atlas remains reachable during the opening. Replay is available after the opening has been dismissed.

## Implementation and ownership

- \`index.html\` owns the browser presentation, narrative timing, skip/replay controls, reduced-motion behavior, and same-tab arrival trace.
- \`tools/ArrivalVisualize\` creates the cavern SVG through the CPU-side static SVG backend in the real Visualize project.
- \`.github/workflows/pages.yml\` checks out Visualize's development source, runs the generator, and includes the generated \`data/arrival-scene.svg\` in the Pages artifact.
- The existing Blazor WebAssembly campus remains the first-person environment at \`demo/?experience=campus\`.
- The campus and the FSM_API Behavior Lab remain Learning-owned experiences. The cinematic does not move domain implementation into Learning or StoryBuilder.

The SVG is generated from Visualizer geometry and is a static illustration. CSS animates its browser presentation; it is not a live 3D cavern, a GPU rendering session, a Physics simulation, or an output from Renderer. The campus handoff is a separate Blazor/WebGPU experience with its own documented implementation and limitations.

## StoryBuilder coordination

The shared visual handshake is stamped into every HTML document in the assembled Pages artifact: 👐 **JAZZ HANDS** remains visible, links to the StoryBuilder Pages experience, and respects reduced motion. The build validates its presence on every HTML document. The shared narrative and visitor-handoff conventions follow StoryBuilder's [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) and [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md).

StoryBuilder owns shared narrative grammar and continuity patterns. Learning owns the university story, factual claims, assets, interaction choices, campus implementation, and its evidence. This page consumes the shared design contract without adding a runtime dependency on StoryBuilder.

## Accessibility and visitor control

- The opening is silent by default; no audio plays automatically.
- The sequence has immediate skip and explore actions, plus replay.
- Enter and Escape dismiss the sequence.
- \`prefers-reduced-motion\` disables the timed camera movement and automatic progression.
- The Capability Atlas remains available without entering the campus.
- The campus itself provides the first-person controls and in-world help.
- The arrival trace is optional, same-tab session data shaped like \`SemanticIntent\`; a storage failure never blocks entry.

## Evidence boundaries

A successful Pages build can verify that the Visualize generator ran and the SVG was assembled into the artifact. It does not verify how the scene looks on every display, prove a live 3D renderer, or establish that the visitor completed a lesson. Browser/device validation remains a separate observation.

## Verification

The Pages workflow runs the .NET 10 generator before assembling the site and asserts that the generated SVG exists and is non-empty. After assembling all root and Blazor HTML documents, it stamps and validates the Jazz Hands signature across every HTML file. The existing adapter test suite, showcase publish, and capability-catalog validator remain separate build steps. Pushes and pull requests assemble and validate artifacts without publishing; deployment requires an explicit `workflow_dispatch` on `development` with `deploy: true`, then uses the pinned CiAi reusable deployer.
