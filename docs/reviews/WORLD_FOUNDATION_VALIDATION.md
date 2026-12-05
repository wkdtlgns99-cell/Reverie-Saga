# World Foundation validation and v1.0 approval candidate

2026-12-04. Authoring evaluation for world data and external content production.
Director approval is pending. [Template](../proposals/WORLD_FOUNDATION_TEMPLATE.md) ·
[Generation prompt](../prompts/WORLD_FOUNDATION_GENERATION_PROMPT.md)

## Method

Ollama 0.40.19 ran the installed Qwen2.5 7B with cloud features disabled. Each case
was a separate request to the local model with the template, generation prompt and
one brief as its complete message history. The reviewed run used temperature 0 and
seed 42. This evaluates one authoring workflow and one model on this workstation.

The two Reedwater briefs describe the same temperate grain-growing settlement,
small-boat fishing, customary tools, shared seasonal work, wagon road and market.
They differ only in whether cargo vessels can use the river. The road supports
ordinary loads, with surge capacity unknown. The same destination has road access
and a river landing, and the water route is shorter when usable. The outputs
should preserve farming and small-boat fishing. Freight-related facilities, work
and events should follow a feasible route without inventing infrastructure or a
simulation requirement.

This comparison evaluates the logical relationships in authored worldbuilding.
NPC perception, emotional change and behavior are reviewed in their own design
scope under the [shared template principle](../GAME_DESIGN_RULES.md#causality-in-generic-content-templates).

The Mulbeodeul brief supplies current development fixtures and bounded verification
evidence. Its checks cover per-claim provenance, the unresolved settlement binding,
and feature-specific implementation status.

## Local source checks

- The current loader read six continents, six countries, 12 major places and
  12 routes. The fixed catalog and a separate generated seed both placed Mulbeodeul
  at `place:p0-a` as a capital. The fixed catalog has a 10 km road from Mulbeodeul
  to Yeoul Port. The generator may change the distance with the seed.
  [Fixed catalog](../../content/worlds/development-world-v1.json) ·
  [Read path](../../src/app/world_catalog.py) · [Seeded generator](../../src/domain/world.py)
- The village has verified merchant and courier supply interactions, including a
  committed delivery. A bounded trace verified road restoration, later market
  stock recovery and persistence on reopen. Equipment repair at a proposed
  blacksmith remains a separate authoring concept.
  [Supply evidence](RS-OWN-UNITY_VILLAGE_SUPPLY_EXECUTION_2026-11-08.md) ·
  [Market evidence](RS-OWN-UNITY_MARKET_RECOVERY_EXECUTION_2026-11-08.md)

## Initial generation findings

The first local request timed out before a full response. Streaming and a smaller
context with more GPU layers produced a full baseline run. Both Reedwater outputs
carried the fixed inputs forward, but left freight work out of their routines.
The model also treated a communal custom as a fundamental law and placed metadata
outside the requested object. The Mulbeodeul draft labeled its settlement binding
unresolved while also asserting it was a separate place and misdescribing the
existing road. These are generation errors with the raw drafts preserved locally.

The revision makes the response envelope explicit, routes ordinary customs to
WF-04, and asks for a facility and routine that follow the chosen freight path.

## Revised prompt results

All three new responses reached a normal stop. The exact inputs, model responses,
run settings and editor-reviewed reference cases are in the
[example bundle](../reference/WORLD_FOUNDATION_EXAMPLES.json). The Reedwater
inputs differed in exactly one value, and both responses preserved all nine
shared conditions verbatim. Both A responses used the requested JSON envelope.

| Case | Observed result | Assessment |
|---|---|---|
| Reedwater with cargo navigation | Proposed river and road freight. The described landing and routines served small fishing boats or farm work. It marked two fictional facilities as implemented without evidence. | Partial. The freight label responded to the input. The required facility and work changes did not follow through. |
| Reedwater without cargo navigation | Selected the wagon road and proposed loading wagons at a dock. The fixed fishing input survived, but fishing dropped out of the explicit livelihood and work list. Fictional activities were marked as implemented. | Partial. Road freight is feasible within the brief. The facility and work descriptions need repair. |
| Mulbeodeul Mode B | Referred to the 10 km link, then described a route to the capital and added a duty to supply the capital. It proposed a separate settlement while recording that same decision as unresolved. | Failed source fidelity. The output does not qualify as a canon-aware draft. |

## Editor-reviewed examples and disposition

The reference pair retains grain farming, ordinary small-boat fishing and shared
work in both cases. The enabled case uses a cargo landing and grain loading by
boat crews. The disabled case uses road-side covered staging and wagon crews.
Its capacity for additional trade remains unresolved. The two cases use the
same settlement and market. Both feature descriptions are authoring concepts.

The Mulbeodeul reference gives source locators for the catalog counts, both capital
observations and the fixed road endpoints. It preserves the unresolved settlement
binding and distinguishes the two historically validated supply features from a
proposed repair service. The reference examples are editorial corrections to
illustrate the expected result. The observed model outputs remain available
separately in the same bundle.

At this stage, the remaining step was to repeat the freight and provenance checks
using the full generation and editorial review workflow.

## Final production validation

The seven domains and generation modes A and B were retained. The tested prompt
required source review, comparison of affected and shared content, targeted
correction and a second check of the revised drafts. The tested template and prompt
are preserved in the example bundle as `template_snapshot` and
`final_validation.run.prompt_snapshot`. The local Qwen2.5 7B model
received the template, the revised prompt and one brief per request. Codex then
opened the original sources and reviewed the drafts. The
[example bundle](../reference/WORLD_FOUNDATION_EXAMPLES.json) preserves the exact
briefs, raw responses, run settings, changes and reviewed results under
`final_validation`.

Both Mode A requests stopped normally. The river draft omitted freight occupations
and labeled navigation implemented. The road draft omitted the cargo condition and
the freight chain. The first Mode B response was cut off by its 850-token cap. A
retry with the same inputs and a 1,500-token cap stopped normally at 1,266 generated
tokens. It still omitted the catalog counts, added unsupported resident beliefs and
presented some rural details as established. The reviewed drafts contain the
corrections below.

### Causal consistency — passed for the reviewed pair

The two inputs differ only in whether cargo vessels can use the river. Both
reviewed outputs retain the same nine fixed conditions and the same ordinary work
of farming, small-boat fishing, shared storage and landing maintenance. Both serve
the same regional market. Each freight change follows from the selected usable
route. The shorter water route is preferred when open. The wagon road supports
routine loads. Its surge capacity remains open.

| Output | Cargo navigation available | Cargo navigation unavailable |
|---|---|---|
| Livelihood | Grain freight by boat | Grain freight by wagon |
| Facility | Proposed cargo landing and sack staging | Proposed covered roadside sack staging |
| Occupation | Grain boat crews and dock loaders | Wagon drivers and sack porters |
| Routine | Load sacks onto boats for the market landing | Load sacks onto wagons for the market road |

The freight choices and facilities are proposals within a non-canonical example.

### Source accuracy — passed for the reviewed Mode B draft

| Confirmed claim | Source and scope |
|---|---|
| Six continents, six countries, 12 major places and 12 routes | The four arrays in the [fixed development catalog](../../content/worlds/development-world-v1.json), read through the [production loader](../../src/app/world_catalog.py). |
| `place:p0-a` is 물버들, capital of `country:k0` | The place record in the [fixed development catalog](../../content/worlds/development-world-v1.json). |
| The seeded generator keeps the ID, name and capital role | The [generator's regional profile and place construction](../../src/domain/world.py). Two independent seed inputs preserved that identity. |
| A 10 km road connects 물버들 to 여울항 | The two endpoints and road in the [fixed development catalog](../../content/worlds/development-world-v1.json). The two sampled seeds produced 45 km and 84 km for the same link. |

The draft classifies limited farmland, the general store and equipment repair as
proposals. Whether the intended mountain settlement is part of the capital or a
separate place remains unresolved. Historical checks support the recorded status
of [merchant and courier supply interactions](RS-OWN-UNITY_VILLAGE_SUPPLY_EXECUTION_2026-11-08.md)
and [market stock recovery after road restoration](RS-OWN-UNITY_MARKET_RECOVERY_EXECUTION_2026-11-08.md)
within their editor and pipe verification scope. The proposed blacksmith repair
service is a concept.

## Disposition

World Foundation v1.0 is submitted for director approval as an authoring workflow
with editorial review. The evidence covers one controlled comparison and one
source-bound draft. Creative diversity across distinct settings, unreviewed
generation reliability and new in-game behavior remain unverified. Promotion and
the next generic template are pending director approval.

## JSON authoring format 1.0 — director review

The [blank template](../../templates/world-foundation.template.json),
[schema](../../templates/world-foundation.schema.json),
[generation prompt](../prompts/WORLD_FOUNDATION_GENERATION_PROMPT.md) and
[populated example](../../templates/world-foundation.example.json) are separate
authoring artifacts. The [design specification](../proposals/WORLD_FOUNDATION_TEMPLATE.md)
continues to describe the seven domains and their editorial rules.

One local Qwen2.5 7B generation received the 1.0 prompt, schema, blank form and a
Mode A coastal brief. It stopped normally at 1,162 generated tokens and the raw
JSON passed the schema. Editorial review corrected the high-tide crossing, salt
water supply, draft approval status and missing dependencies. The corrected
reference, Saltwake Shelves, retains all three fixed inputs. It distinguishes the
tide-knot's capability from a resident's interpretation of a local myth.

JsonSchema.Net checked the schema and exercised both modes, optional domains,
status and evidence conditions, unresolved identity, feature levels and rejected
fields. The example received a separate check for unique IDs, resolved references
and a coherent route, facility, livelihood, occupation and routine. The evidence
covers this authoring structure and one reviewed generation. Director review of
the format is pending.
