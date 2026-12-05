# Hierarchical content and dynamic narrative roadmap

Design proposal for downstream work. The active deliverable is the
[World Foundation authoring revision](REVIEW.md).
[Product and gameplay authority](../../docs/MASTER_GAME_ARCHITECTURE.md#7-runtime-content-and-provider-access)

## Existing capabilities and gaps

| Existing path | Useful behavior | Open work |
|---|---|---|
| [World catalog](../../src/app/world_catalog.py) and [settlement materialization](../../src/engines/world_population.py) | Resolve development or seed-derived world/social/transport definitions and elaborate a supported settlement path. | No World Foundation import, cross-family generation coordinator or accepted dynamic catalog registry. |
| [Narrative catalog](../../src/adapters/narrative_catalog.py) and [description contract](../../src/contracts/narratives.py) | Compile, pin and load validated descriptive records, with project creation and bridge consumers. | No narrative arc, plot-thread, clue or reveal authority. |
| [NPC memory query](../../src/app/npc_memory_query.py), [memory brief](../../src/app/npc_memory_brief.py) and [dialogue plan](../../src/app/npc_dialogue_plan.py) | Select NPC-scoped quest evidence and build a bounded dialogue planning input tied to current source/configuration. | No generalized individual epistemic timeline, plot-aware retrieval or enforced spoiler projections for confidential lore. A separate NPC review owns psychology, values, emotion, trust and action consistency. |
| [Event ordering](../../src/orchestration/events.py), [turn transaction](../../src/orchestration/turn.py), [SQLite](../../src/adapters/sqlite_store.py) and [replay](../../src/orchestration/replay.py) | Order queued events and commit supported gameplay state, with durable checkpoints and pinned replay inputs. | Decide how accepted novel content, clue observations and authorized revelations enter existing transactions before adding state. No verified narrative persistence or replay. |

## Truth, access and change

Fictional truth and editorial approval are independent. Confirmed truths may be
protected; public assertions may be attributed and undetermined. A group may
know, believe, hypothesize or spread misinformation independently of a claim's
truth. A reservation identifies a content record; the existence or classification
of its referent needs an owning definition or confirmed claim. A world claim can
refer to protected facts with a canonical scope and time anchor. Keep exact
hidden content in the relevant Deity, History, NPC or other owner. Narrative
references those facts to plan discoveries. Expanding a list follows its actual
scope, time, law and approval, including any explicit closed roster.

| Development | Authority and effect |
|---|---|
| Discover a hidden entity that already exists | Resolve its protected canonical fact at the pinned revision. A valid discovery adds observation/knowledge. |
| Resolve a deliberately open explanation | Preserve previously observed evidence. Stage a compatible resolution. The current draft requires editorial approval. Introduce a separate runtime authorization contract before allowing automatic resolution. |
| Create a new entity | A supported, causally justified future event can introduce it if applicable rules allow. Persist the accepted definition and state change when that integration exists. |
| Claim a new entity existed in a closed earlier roster | Reject the contradiction in that scope and time. A real editorial correction needs owner approval and a new revision. |
| Break a timeless law | Require an applicable owning exception or a new approved law revision. An AI proposal or revelation supplies neither. |

Use role-specific context construction before any model call. The planner can
retrieve protected truths within its authorized scope. An NPC receives only
public setting material relevant to its viewpoint and observations, memories and
beliefs it is entitled to have. A scene writer receives the approved presentation
facts and those secrets that the requested scene can actually disclose. Filter
linked identifiers, titles, summaries, examples, caches and prompt previews as
well as the direct fact. A world-level protection marker is an authoring
boundary; access at runtime needs an implemented projector. Local output, packaged
assets and saves can be inspected outside the game. Spoiler control in generated
output and security of shipped data require separate qualification.

## Ownership and integration

- **Narrative/Story** owns scope, themes, arcs, possible paths and future plans.
  Use nested chapters, scenes, plot threads and clues until independent reuse or
  tracking calls for their own contracts. Scenario, Quest, Dialogue, Puzzle and
  Event own their playable definition and binding. A writer proposes content;
  accepted prerequisites and effects go through the appropriate gameplay owner.
- **Plot threads** require stable IDs, planned/adaptive/emergent origin, event or
  brief provenance, entity and evidence references, prerequisites, possible paths,
  status and a history of revisions. Store an observation with exact shown content
  or a pinned presentation reference, who observed it and when. Preserve evidence
  if an interpretation or plan changes. Support dormant, missed, abandoned and
  expired threads, multiple lawful discoveries and resolutions, and clues the
  player finds earlier than expected.
- **State** owns committed events, decisions and consequences. NPC and player
  knowledge refer to first-hand or received observations and track interpretation
  separately. Derive story views from those sources. Persist accepted new content
  and essential thread state via the existing application/commit boundary once
  the new state contracts are qualified. Load and replay pin the same inputs and
  consume prior accepted choices without provider calls.
- **Retrieval** resolves mandatory references, permissions and chronology by exact
  ID and revision. Keyword/vector retrieval can suggest optional material after
  filtering access. Summaries carry references back to source events and cannot
  replace those records.
- **Generation** can stage Director/Plot Architect planning, scene writing and
  Critic review in one model through separate steps. Canon validation checks ID,
  authority and effects deterministically; a Memory/State responsibility builds
  scoped context from existing records. Retrieve after an actual event, propose a
  few developments, review impact and agency, generate the player-facing view,
  validate the disclosure and commit accepted effects. Keep routine dialogue on
  its existing lighter path. Use bounded planning windows and cached pinned context.
  Option C requires a complete authored path and deferral or authored fallback
  on unavailable optional generation.

Planned foreshadowing works backwards from a confirmed protected truth with
multiple believable evidence paths. Adaptive foreshadowing fixes the observed
evidence while preserving the openness of its meaning. Accept and pin the
answer before presenting evidence that uniquely establishes it. For a major
mystery, establish the answer early enough for meaningful deduction. Emergent foreshadowing
starts from a committed world or player event, stages a new thread and plants
future clues. It can reinterpret compatible events with their original context
intact. It cannot invent events or evidence retroactively. Narrative planning may
iterate with the unapproved foundation. Once accepted, use owner approval to
make editorial revisions and validated events to develop mutable state.
Allow branches to reach distinct outcomes, let NPCs pursue alternative goals,
and permit the player to leave a thread dormant, unresolved or failed.

## Sequence and acceptance

| Order | Scope and gate |
|---|---|
| Joint World Foundation review and approval | Confirm ownership, exception and truth boundaries, and desired template shape on contrasting settings. |
| Example package and library review | Self-contained START_HERE, brief, target form/schema/prompt with all dependencies, applicable rules, approved pinned context, version/status and acceptance instructions. Include examples only when useful. Review internal links, scope, structure, references, originality, diversity and causality. Keep references non-canonical. Reusable request: “Prepare a self-contained reference-generation package for [target/version], using [brief] and [selected pinned inputs].” |
| Shared references and rich downstream owners | Prioritize shared pins and validation, Magic System/Species, Culture/Religion/Deity/Language, geographic owners, Economy/Currency/Faction/Institution/Resource/Transport, Facility/NPC/Creature and Item/Equipment/Skill. Stage History/Era/Calendar and Civilization/Cosmology/Metaphysics where dependencies demand them. Group Governance/Law, Profession, Shop, Companion, Crafting/Rune, Puzzle, Legendary and audiovisual modules by ownership/reuse. A registered kind records a possible target. Verify each implemented contract independently. |
| Narrative contract and rulebook | Specify Narrative with arcs, chapters, scenes, threads, clues and payoffs, plus compatible Scenario/Event/Quest/Dialogue, authoring permissions, viewpoints and NPC integration. Start with author-reviewed drafts alongside the foundation. Resolve activation and persistence contracts before runtime work. |
| Cross-family generation qualification | Exercise World → Magic System → Skill, World → Species → NPC, Culture/Religion/Language → Nation → Settlement → NPC, World → Continent → Nation/Region → Settlement → Facility, and Nation/Resource → Trade Network → Transportation. Exercise a legal default variation and reject wrong kinds, bad pins, unauthorized edits and unresolved dependency cycles. Check semantic coherence with matched briefs. |
| Bounded dynamic narrative pilot | Use one preplanned hidden truth, one deliberately open mystery and one emergent thread from an actual unexpected action. Give NPCs distinct evidence and motives. Exercise initial definitions → authorized committed event → changed current state. Verify the tests below before increasing duration. |

## Pilot evidence and costs

Run matched scenarios against a simple direct-generation baseline. Exercise the
expected path, skipped clue, early discovery, unexpected alliance, unavailable or
dead NPC, emergent opportunity, retroactive false fact, and interrupted or
save/reload/resumed play. Also test an uninformed NPC, a poisoned or stale pinned
reference and rejected proposals preserving state. Require exact continuity of
observed evidence and actual outcomes across reload/replay. Verify multiple
valid reveal opportunities and consequence-preserving replanning. A story may
remain unresolved because of valid player choices.

Measure contradiction, unsupported disclosure/revelation, invalid transitions,
lost important threads, preserved player choices, latency percentiles, provider
calls, input/output tokens and cost per accepted development. Use human review
for coherence, originality, pacing, character consistency, setup/payoff and
emotional impact. Prefer depth at significant transitions, cap active threads and
candidate work, and reuse retrieved sources. Select budgets and runtime authority
after measuring the pilot. Model selection, pricing, long-form quality and
performance are unqualified. The current scope is schema and authoring review.
