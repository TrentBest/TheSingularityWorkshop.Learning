# Creative Experience Brief
## Turn an idea into an experience someone can explore

You do not need to know the Workshop's architecture or write code to begin. Bring a subject, question, image, sound, story, model, or experience you wish existed. This brief helps turn that spark into a small, testable creative direction.

> **Working rule:** begin with the experience you want a person to have. Let that experience reveal which technology is useful.

---

## 1. The spark

**What do you want to make, explain, express, or let someone discover?**

Describe it in a few sentences. It can be a story, a place, a soundscape, a scientific idea, a simulation, a game mechanic, an exhibit, or something that does not fit a category.

---

## 2. The person entering the experience

**Who is it for, and what might they bring with them?**

- What might they already know?
- What might surprise or delight them?
- What should they be able to understand, feel, decide, or create by the end?

Avoid assuming that every visitor has the same background, device, ability, or preferred way to interact.

---

## 3. The moment that matters

Complete this sentence:

**I want the person to realize / discover / experience** ______________________________

What is the one moment that would make the experience worth entering?

---

## 4. Choose the experience ingredients

Mark anything that genuinely helps express the idea. You do not need all of them.

- [ ] A place to enter and explore
- [ ] A visual scene, diagram, model, or animation
- [ ] Sound, music, voice, or spatial audio
- [ ] A character, guide, or authored narrative
- [ ] An interactive object or meaningful choice
- [ ] A simulation with rules and observable outcomes
- [ ] A puzzle, challenge, or game-like progression
- [ ] A creative tool for the visitor to make something
- [ ] A record, reflection, or evidence trail
- [ ] Something else: ______________________________

For each selected ingredient, write what it contributes—not just what technology it might use.

---

## 5. Sketch one visitor journey

| Beat | What the visitor experiences |
|---|---|
| **Invitation** | Why would someone enter? |
| **Arrival** | What do they first see, hear, or understand? |
| **Discovery** | What can they inspect or learn? |
| **Action** | What meaningful choice or experiment can they make? |
| **Response** | What changes, and how can they tell? |
| **Meaning** | What should they take away or want to explore next? |

A compelling first slice can be one room, one scene, one interaction, or one clear before/after comparison.

---

## 6. What must be true?

List the rules the experience must respect.

- Creative intent: what must not be lost or misrepresented?
- Accessibility: what alternatives are needed for sight, sound, movement, reading, or input?
- Safety and privacy: what should never be collected, exposed, or triggered without consent?
- Technical reality: what devices, performance, offline behavior, or runtime constraints matter?
- Evidence: what is authored fiction, what is a model, and what is a verified technical result?

---

## 7. Find the right Workshop domains

Use this as a discovery map, not a promise that every combination is already integrated:

| If your idea needs… | Explore the owning domain |
|---|---|
| A lesson, guided discovery, or learner progression | Learning |
| A shared-world story, character, or authored narrative | StoryBuilder |
| A place, district, or geographic identity | City / WebPage |
| Visual structure and semantic presentation | GUI |
| Visualization pipelines and visual data | Visualize |
| Rendering and presentation execution | Renderer |
| Physical behavior or simulation | Physics |
| Input meaning and interaction contracts | FSM_UserIO |
| State-machine behavior and execution | FSM_API / host |
| Sound, music, or audio assets | CreatorNetwork / SFX domains |
| A runnable interactive world | The relevant Experience and host repositories |

Follow the owning repository's current documentation, implementation status, and tests before relying on a capability. A link to a domain is a discovery path, not proof that a finished end-to-end integration exists.

---

## 8. Define the smallest convincing prototype

**What is the smallest version that can communicate the idea?**

- What will the visitor see or hear?
- What one action can they take?
- What observable response proves the action mattered?
- What can remain a storyboard, static asset, or manual step in this first version?

**How will you judge it?**

Choose one or two signals: visitor can explain the idea, complete a meaningful interaction, compare outcomes, identify a limitation, or create a small artifact. Do not substitute visual polish for the intended result.

---

## 9. Review, credit, and improve

After showing it to someone:

- What did they understand without explanation?
- Where did they hesitate or become confused?
- What did they try that you did not expect?
- Which creative contributions, sources, and technical owners need credit?
- What should change in the next revision?

Keep authored story, creative intent, simulation output, and engineering evidence visibly distinct.

---

## Stop here—or build further

This brief is a starting point, not an application form or a requirement to use every Workshop package. You can use it to plan a paper prototype, a classroom activity, a storyboard, an interactive exhibit, or a playable experience.

- Educator route: [The Teacher's Workshop](TEACHERS_WORKSHOP.md)
- Learn how the technology fits together: [Technology Atlas](TECHNOLOGY_ATLAS.md)
- Start from a concrete technical problem: [Start Here](START_HERE.md)

**Capability honesty:** this brief does not create a project, invoke a runtime, store visitor data, or establish an integration. It helps you describe the experience. The relevant domain owners and their current evidence determine what can be built today.
