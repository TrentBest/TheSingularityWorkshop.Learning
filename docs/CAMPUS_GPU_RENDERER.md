<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated moniker" width="720" /></a></p>

# Campus WebGPU backend proof

## What runs

The first-person campus uses Visualize's public Visualizer, VisualizerFrame, geometry/material resources, and IVisualizerBackend contracts. CampusWebGpuBackend is the browser host adapter. It translates Visualize geometry and draw commands to a WebGPU canvas surface; the WGSL pipeline performs indexed drawing with depth testing and directional lighting.

The campus catalog's buildings, paths, and plaza are submitted as indexed geometry. Building footprints now generate simple gabled roof planes, end gables, entrance canopies, window rhythms, side windows, and corner piers, giving the campus recognizable architectural profiles while retaining its intentionally low-poly prototype character. The repeated grove trees use one reusable tree mesh plus eighteen Visualize instance records, and seven moving visitor figures share a second character mesh with revisioned per-visitor transforms. The scene therefore exercises the public instance-buffer and draw-command contracts with two distinct repeated-geometry groups. C# uploads each geometry revision once through the backend. The adapter also resolves Visualize instance resources and serializes each instance as an 80-byte record: a 4×4 transform (16 float32 values) followed by an RGBA tint (4 float32 values). The browser caches GPU storage buffers by resource ID and revision, binds the selected buffer per draw, and submits `instanceCount` / `firstInstance` to `drawIndexed`. Non-instanced commands use an identity-transform, white-tint instance record. The first-person camera supports horizontal and vertical mouse-look (and two-axis touch-look), with pitch clamped to avoid camera inversion. Campus movement resolves horizontal and depth axes separately, allowing a learner to slide along a blocked building edge instead of having an entire diagonal step rejected. The WGSL pass combines directional diffuse and hemisphere ambient lighting with distance-based atmospheric fog; this improves depth separation but is not a shadow-mapping or physically based lighting system. The browser owns and disposes the WebGPU device and buffers; world meaning and campus/course state stay in the Blazor host.

There is no Three.js or external scene engine.

## Scope and evidence

This is the first executable GPU backend proof attached to the Visualize contract, not a production renderer selection or performance claim. Current capability report:

- WebGPU presentation surface: supported when the browser exposes navigator.gpu.
- Indexed triangle rendering and depth buffer: implemented.
- Two-axis first-person camera look, including bounded pitch: implemented in the browser input bridge and Blazor camera.
- Directional + hemisphere lighting and distance-based atmospheric fog: implemented in the WGSL campus pass; no dynamic shadows, environment maps, or physically based materials are claimed.
- GPU instance-buffer upload, revision-based cache invalidation, and indexed instanced-draw submission: implemented in the adapter/shader. The five focused adapter tests passed in workflow #162; `supportsInstancing` remains false pending a real browser/device run of the repeated-geometry campus scene.
- GPU compute, indirect drawing, and timer queries: not implemented in this proof.
- Renderer Event Horizon scheduling and distant representation reuse: not yet connected.
- Basic architectural silhouettes: implemented as low-poly gabled roof planes, front gables, plinths, framed entrances, facade window rhythms, side windows, and corner piers generated from each catalog building footprint. These remain procedural teaching meshes, not authored high-fidelity architecture. Seven ambient visitors now share one low-poly character mesh and move around the central plaza on deterministic elliptical paths. Their transforms and subtle step-bob are uploaded through revisioned Visualize instance data; this is decorative presentation animation, not pathfinding, conversation, scheduling, or a crowd simulation. Authored high-fidelity architecture, richer material/texture variation, dynamic lighting/shadows, spatial audio, and more capable agent behavior remain future immersive-world work.
- Device/driver runtime validation: dependent on the learner's browser and hardware; CI compilation does not prove a hardware run.

Pages are served over HTTPS. The host displays an initialization message if WebGPU is unavailable and does not silently substitute the CPU SVG backend. The separate city/campus orientation maps remain generated SVG artifacts.

## Data flow

```text
WebPage campus catalog
        ↓
Blazor builds Visualize geometry/material resources
        ↓
VisualizerFrame (camera, perspective, indexed draw)
        ↓
Visualizer.RenderAsync
        ↓
CampusWebGpuBackend : IVisualizerBackend
        ↓
WebGPU buffers + WGSL pipeline + depth texture
        ↓
campus canvas
```

Focused adapter tests cover instance payload packing, revision changes, missing resources, invalid instance ranges, and the non-instanced fallback. All five passed in workflow [#162](https://github.com/TrentBest/TheSingularityWorkshop.Learning/actions/runs/41724908736); the browser showcase also built and the static-site artifact was uploaded, but that run's deploy job was skipped. A subsequent complete development-branch build and GitHub Pages deployment succeeded in workflow [#171](https://github.com/TrentBest/TheSingularityWorkshop.Learning/actions/runs/41988374091), including the focused adapter tests and static-site assembly. The repeated-geometry campus scene submits eighteen tree instances against one mesh. The remaining instance-proof gate is a browser/device capture; do not infer hardware validation from CI compilation or successful site deployment. The current camera/lighting improvements are source- and build-verified only until a browser/device visual pass is recorded. Compute-to-render and device-loss recovery remain separate future experiments.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
