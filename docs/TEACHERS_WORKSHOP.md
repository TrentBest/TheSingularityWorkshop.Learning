<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated moniker" width="720" /></a></p>

# The Teacher's Workshop
## A practical tutorial series for making teaching easier with useful technology

**Purpose:** help educators reclaim time, create richer learning opportunities, and use technology with confidence—without requiring them to become software engineers.

This is a Learning-owned curriculum proposal and implementation roadmap. It is not a claim that every proposed teacher-facing tool, classroom integration, account system, or AI workflow is already available. Each lesson must identify the capabilities it actually uses, the owner of those capabilities, and the evidence that supports its claims.

## The promise

Teachers should not have to spend their evenings fighting disconnected tools, rebuilding the same materials, or learning an entire software stack just to give students a better learning experience.

The series teaches a practical progression:

1. Start with a real teaching task and the time it consumes.
2. Design a reusable learning activity around a clear outcome.
3. Use the Workshop capabilities that genuinely reduce effort or improve understanding.
4. Give students meaningful ways to explore, practice, and demonstrate understanding.
5. Inspect evidence, improve the activity, and reuse it.

The teacher remains the educator and decision-maker. Technology should remove friction, make options visible, and support professional judgment—not replace relationships, expertise, or classroom context.

## A workshop for creative minds

Educators are not the only people who can make something meaningful with this technology. Artists, storytellers, designers, musicians, modelers, researchers, students, and curious builders can bring a subject they care about and discover new ways to express it.

The invitation is deliberately broad: **bring your idea; learn the tools only as far as your idea needs them.** A teacher might turn a difficult concept into an explorable demonstration. An artist might make a visual system respond to a learner's choices. A storyteller might make a place teach its own history. A student might build a small experiment and explain what changed.

Learning owns the learning experience and the progression. The specialist repositories own their technical capabilities. Creative work can connect those capabilities without blurring who implements or verifies them. No coding prerequisite is required for the first teacher-facing outcomes; maker extensions can progressively reveal the technology underneath.

## Who this is for

- Classroom teachers who want practical wins without a programming prerequisite.
- Instructional coaches and curriculum designers who build reusable learning materials.
- School and district technology leaders evaluating capability, accessibility, privacy, and support boundaries.
- Technically curious educators who want to progress from using tools to authoring interactive experiences.
- Creative practitioners and students who want to turn an idea, subject, or story into an interactive experience.

The entry route must be useful to a teacher who has never written code. Optional maker extensions can follow the same lesson for educators who want to explore implementation.

## The tutorial series

### 0. Start with the teacher, not the technology
**Question:** What is taking time away from teaching?

- Map one recurring task: preparing a lesson, explaining a difficult concept, creating practice, adapting materials, or reviewing student work.
- Separate the part that requires teacher judgment from the repetitive work that a tool might help with.
- Choose one measurable improvement, such as fewer repeated preparation steps or a clearer way for learners to practice.
- Complete the [Teacher Task Brief](TEACHER_TASK_BRIEF.md): learner need, intended outcome, current workflow, friction point, constraints, and success signal.

**Takeaway:** a small, real problem worth solving—not a technology shopping list.

### 1. Turn a learning goal into a reusable lesson
**Question:** How do I make a lesson easier to prepare and teach again?

- Write a learner-facing outcome in plain language.
- Identify prior knowledge, materials, likely misconceptions, and one observable checkpoint.
- Structure the activity as explain → try → observe → reflect.
- Create a reusable lesson blueprint with teacher notes and a student-facing version.

**Takeaway:** one lesson blueprint that can be adapted for another class or term.

### 2. Make difficult ideas visible
**Question:** How can students see or interact with an idea that is hard to explain with words alone?

- Choose an idea that benefits from a diagram, model, animation, sound, or interactive representation.
- Start with the simplest representation that makes the concept clearer.
- Compare the representation with the underlying concept; identify what it leaves out.
- Explore Workshop visual capabilities through source-backed examples, with GUI, Visualize, and Renderer responsibilities kept distinct.

**Takeaway:** a visual explanation plus a short activity that checks whether the representation helped.

### 3. Build practice students can explore
**Question:** How can learners experiment safely instead of only watching a demonstration?

- Turn a concept into a small, bounded experiment.
- Let students change one meaningful input and observe the result.
- Use explicit rules and state changes where they make the learning objective clearer.
- Distinguish a teaching simulation from a production system or a validated scientific model.

**Takeaway:** a guided practice activity with an initial state, learner action, expected observation, and reflection prompt.

### 4. Make interaction accessible and intentional
**Question:** How do students communicate what they mean, across different devices and abilities?

- Design an activity around the learner's intended action, not a particular keyboard or controller.
- Consider keyboard, pointer, touch, assistive technology, and non-interactive alternatives.
- Teach the difference between an input event, a meaningful request, permission, and an action actually performed.
- Use FSM_UserIO concepts as an architectural learning route; do not imply the current campus prototype is an end-to-end FSM_UserIO classroom integration.

**Takeaway:** an interaction plan with an accessible alternative and an explicit authority boundary.

### 5. Check understanding without creating busywork
**Question:** How can I tell what students understand and what needs reteaching?

- Write questions that reveal reasoning, not only recall.
- Use short checkpoints during the activity.
- Separate participation, completion, correctness, and demonstrated mastery.
- Explore Learning's current orientation checks and Behavior Lab evidence as examples, while clearly distinguishing browser-session milestones from persistent student records or a full student information system.

**Takeaway:** a small assessment plan with what each response does—and does not—prove.

### 6. Adapt one lesson for different learners
**Question:** How can I offer more than one route to the same learning goal?

- Preserve the learning outcome while varying explanation, pacing, scaffolding, challenge, and response format.
- Provide a concise route, a supported route, and an extension.
- Include readable text, captions or transcripts for media, keyboard access, and reduced-motion alternatives where relevant.
- Avoid treating automated adaptation as a substitute for educator knowledge of the learner.

**Takeaway:** a differentiated lesson map that does not create three unrelated lessons to maintain.

### 7. Use AI as an assistant—with the teacher in charge
**Question:** Which preparation tasks can AI help with, and how do I check its work?

- Use AI to brainstorm examples, generate draft explanations, suggest misconceptions, or create alternate practice prompts.
- Verify factual claims against authoritative sources and the teacher's curriculum.
- Check for bias, age appropriateness, accessibility, fabricated references, and inappropriate disclosure of student information.
- Keep human review and approval explicit; never present generated content as verified merely because it is fluent.
- Map any Workshop AI capability to its actual repository owner and implementation status before teaching it as an available workflow.

**Takeaway:** a reviewed preparation artifact and a simple verification checklist.

### 8. Connect a project to the wider world
**Question:** How can students build something meaningful and understand the systems behind it?

- Frame a project around a question students can investigate.
- Break it into models, roles, materials, experiments, and observable milestones.
- Use the Workshop technology atlas to find specialist capabilities and their source repositories.
- Keep the learning activity in Learning; keep technical implementation truth in the repositories that own it.

**Takeaway:** a project brief with a build path, learning checkpoints, and evidence links.

### 9. Reuse, improve, and share responsibly
**Question:** How do I keep a good activity useful without rebuilding it every year?

- Record the intended audience, prerequisites, materials, source revision, and known limitations.
- Gather teacher feedback about preparation time, classroom usability, and learning value.
- Make revisions traceable; distinguish an improved lesson from a newly verified technical capability.
- Share only through a host and workflow that explicitly supports the required access, privacy, and persistence model.

**Takeaway:** a maintainable activity record and a small improvement cycle.

## A consistent format for every tutorial

Every episode should include:

1. **The classroom moment:** a recognizable teaching situation.
2. **The time sink:** what currently makes the task harder than it needs to be.
3. **The outcome:** what the teacher and learner should be able to do.
4. **The walkthrough:** a short sequence with one meaningful action at a time.
5. **The reusable artifact:** a lesson plan, prompt set, visual, activity, rubric, or project brief.
6. **The learner experience:** what students see, do, and reflect on.
7. **The evidence:** what was tested or observed, and what it does not establish.
8. **The accessibility and privacy check:** alternatives, data minimization, and local policy considerations.
9. **The next step:** an optional deeper technical route, never a prerequisite for the teacher's first success.

Prefer downloadable/editable artifacts and concise walkthroughs. A teacher should be able to stop after the first useful result and return later for the advanced route.

## Teaching and technology ownership

| Responsibility | Owner | What the series may claim |
|---|---|---|
| Courses, lesson sequencing, activities, assessment design | Learning | Educational structure and learner-facing guidance |
| Semantic interaction contracts | FSM_UserIO | Only the behavior supported by its current source and tests |
| State-machine behavior and execution | FSM_API / host | Actual transitions and runtime evidence from the owning implementation |
| Visual presentation contracts | GUI / Visualize / Renderer | Each repository's own documented and tested surface |
| Physical models and simulation | Physics and owning domain repositories | Only the models and outputs those repositories verify |
| Narrative continuity and shared-world canon | StoryBuilder | Only authored records with explicit status and provenance |
| Geography and place identity | WebPage / City source | Only catalog-backed places and revisions |
| CI, policy, and engineering verification | CiAi / Gauntlet / repository workflows | Exact workflow, test, and evaluation evidence—not course completion |

A tutorial can orchestrate a path across these domains. It cannot silently take ownership of them or turn a proposed integration into an implemented feature.

## Teacher-first design principles

- **No coding prerequisite:** the first useful outcome must be achievable without writing code.
- **Respect teacher time:** short episodes, reusable artifacts, clear stopping points, and no unnecessary setup.
- **Teacher agency:** educators choose goals, approve materials, and decide what fits their learners.
- **Student dignity:** minimize personal data; do not require public accounts or expose student work by default.
- **Accessibility by design:** multiple ways to perceive, navigate, participate, and demonstrate understanding.
- **Honest capability labels:** distinguish available now, prototype, planned, and externally dependent.
- **Evidence over spectacle:** an impressive experience must still teach the intended concept and disclose its limitations.
- **No hidden surveillance:** learning traces are not automatically grades, profiles, or evidence of mastery.

## Delivery roadmap

### First release: useful before ambitious
1. Publish the teacher pathway landing page and episode map.
2. Produce Episode 0 as the practical [Teacher Task Brief](TEACHER_TASK_BRIEF.md).
3. Produce Episode 1 as a reusable lesson blueprint.
4. Add one worked example using an existing Learning activity, with exact source and workflow evidence.
5. Test the materials with an educator's workflow before expanding the series.

### Next: interactive teacher studio
- A teacher-facing workspace to assemble lesson steps from verified capabilities.
- Reusable templates for objectives, explanations, practice, checkpoints, and reflection.
- Preview of the learner experience before sharing.
- Export/share only when a supported host, access model, and privacy boundary are in place.

### Later: classroom-connected workflows
- Teacher-controlled class/session delivery.
- Durable course and learner progress only with an explicitly designed identity, consent, retention, and access model.
- Assessment/reporting integrations only where the relevant systems and permissions exist.
- AI-assisted adaptation with visible sources, teacher approval, and evaluation.

These later items are roadmap directions, not current product claims.

## First pilot acceptance checks

The first pilot is successful when a teacher can:

- identify one recurring task worth improving;
- create a reusable lesson blueprint without programming;
- deliver the activity using the documented current capabilities;
- identify what students should do and what evidence indicates understanding;
- find the owning source and exact test/build evidence for technical claims;
- explain what data is and is not collected;
- identify an accessible alternative;
- report whether the workflow reduced friction without adding more maintenance.

Measure teacher-reported preparation effort and usability with a small, voluntary pilot. Do not claim time savings until measured with real educators and a stated method.

## Current implementation boundary

The existing Singularity University campus, course catalog, Learning-owned orientation bridge, FSM Workbench, and FSM_API Behavior Lab provide a foundation for showing how a learner moves from explanation to practice and evidence. The campus browser/session bridge is not a persistent student account or a complete classroom management system. The current Behavior Lab executes FSM_API in its .NET host; the campus bridge does not invoke the full FSM_UserIO runtime pipeline. WebGPU runtime behavior still requires browser/device validation.

The first teacher tutorials should therefore be useful as curriculum and reusable planning artifacts now. Any promise of class rosters, durable learner records, automated grading, district integrations, or end-to-end classroom orchestration must wait for the corresponding implementation and evidence.

## Related Learning resources

- [Creative Experience Brief](CREATIVE_EXPERIENCE_BRIEF.md) — for artists, storytellers, designers, musicians, researchers, and builders.
- [Teacher Task Brief](TEACHER_TASK_BRIEF.md) — for educators starting with one classroom friction point.
- [Start Here](START_HERE.md)
- [Learning Journey](LEARNING_JOURNEY.md)
- [Targeted learning plans](plans/INDEX.md)
- [Technology Atlas](TECHNOLOGY_ATLAS.md)
- [Singularity University experience and evidence](SINGULARITY_UNIVERSITY.md)
- [Problem to Proof walkthrough](PROBLEM_TO_PROOF.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
