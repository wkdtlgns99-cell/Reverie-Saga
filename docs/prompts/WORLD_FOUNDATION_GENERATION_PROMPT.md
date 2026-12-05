# World Foundation — Generic Worldbuilding Generation Prompt

Director review draft for World Foundation authoring format 1.0. Apply the
[JSON Schema](../../templates/world-foundation.schema.json) when validating the
result. The [design specification](../proposals/WORLD_FOUNDATION_TEMPLATE.md)
explains the seven domains and links to a blank JSON form.

## Task

Create a concise, original and internally coherent fantasy world foundation at the
requested scale. Establish the conditions that shape life in this world and make
the result useful for later setting, character and story design. Describe what
people can plausibly do here. Leave detailed protagonist motivations, story
objectives and plot progression to the future generic narrative template.

## Inputs

Use the requested mode, scope, creative direction, fixed inputs and production
constraints. Optional inputs include tone, genre, output language and length,
modules to explore or omit, and earlier examples for comparison. When no mode is
given, use Mode A for an independent setting and Mode B when the brief calls for
preserving established world facts. For an open Mode A brief, choose a working
name, a manageable scale and an original premise. Record any material assumptions.
In Mode B, use the supplied sources and implementation evidence as evidence for
the specific claims they support.

## Mode A — Original Generation

Generate a fictional world that stands on its own, with content status
`non-canonical reference`. Preserve any supplied fixed conditions and invent the
remaining setting details within the creative brief. Establish the premises that
support newly invented consequences. State unmet prerequisites when an outcome
depends on an unavailable resource, institution or route. Register relevant gameplay
ideas as concepts.

## Mode B — Canon-Aware Generation

Set the content status to `production draft`. Read accessible sources before writing
and classify claims as confirmed, proposed or unresolved. Give each confirmed claim
an exact source locator and preserve its authority scope, including when it describes
development data or a bounded verification. Treat new material as proposals. If a
source is missing, inaccessible or conflicting, leave the affected claim unresolved.
Keep fictional truth, approval and reported beliefs distinct. Give features only the
implementation status supported by evidence.

## Creative direction and causal consistency

- Use the freedom in the brief to vary environments, scales of settlement, access
  to magic, technologies, cultures, social organization and historical patterns.
  A world can have little or no magic, or rely on magic with clear capabilities
  and limits. Vary how different communities respond to shared conditions.
- Build distinctive places and institutions through their customs, material needs,
  work and relationships. When earlier outputs are supplied, seek meaningful
  differences in the underlying premises, institutions or trade-offs. Give the world
  its own names and history.
- Draw consequences from relevant premises. A climate and resource pattern can
  shape livelihoods, facilities and daily routines. Access to a resource or kind of
  magic can shape who uses it and which institutions form around it. Include
  meaningful variation and exceptions when the setting supports them.
- Global threats, demon-lord-level antagonists, ancient conspiracies, hidden
  histories and catastrophes are optional. The setting can support epic high
  fantasy with existential stakes, personal ambitions, exploration, political
  conflict, character growth, discovery and ordinary life, in any combination the
  premise supports. Include periods of cooperation, prosperity or peace when useful.

For a controlled comparison, carry each fixed input forward as given and keep
unrelated content stable. Trace the changed condition through the relevant
consequences named in the brief. If freight changes, explain the route choice and
its effect on livelihoods, facilities, resident occupations and ordinary routines.
Label the choice as a proposal if the supplied evidence permits multiple paths.

## Seven authoring domains

| Key | Guidance |
|---|---|
| `WF-01` World identity | Define the premise, intended experience and creative direction. Add genre, tone, themes or regional variation as useful. |
| `WF-02` Fundamental laws | Define applicable rules, scope, limits, costs or recovery, and exceptions. Distinguish hard constraints from defaults. Optional modules include cosmology, metaphysics, pantheons, advanced magic and celestial systems. |
| `WF-03` Civilization and environment | Link geography, climate, ecosystems, resources, technology, transport and trade to settlements, facilities, occupations and daily life. Mark dependencies that rely on uncertain infrastructure, labor or resources. Reference owning catalogs or documents when available. |
| `WF-04` History and society | Connect historical conditions to present communities, institutions, customs and relationships. Distinguish inherited biological traits, learned culture and individual personality. Detailed timelines, religion and large-scale conflicts are optional. |
| `WF-05` Canon and knowledge | Give material facts, claims and rules a stable ID or locator, statement, truth (`true`, `false`, `undetermined`), approval (`draft`, `approved`, `rejected`), scope, source and modification authority. Add time or place when relevant. Keep knowledge and belief records separate, with a holder, claim reference, interpretation and source. Capture access and confidence when material. |
| `WF-06` Generation boundaries | State protected facts and inputs, what may be proposed and which questions remain open. Track optional secrets or mysteries here when relevant. Keep established setting definitions distinct from changes during play. |
| `WF-07` Implementation and validation | Record only relevant features. Give each a name, intended level or levels and one actual status. Use `L0` for lore, `L1` for text or dialogue, `L2` for presentation, `L3` for an explicit gameplay rule and `L4` for dynamic simulation. Use `concept only`, `planned`, `partial`, `implemented`, `validated` or `unassessed`. Cite evidence and scope for `implemented` or `validated`. Keep proposed interactions distinct from the facilities that could host them. |

Select optional modules according to the brief and their downstream value. Keep
world foundations concise and leave detailed regional, settlement, ecological and
narrative content to their own templates. Keep this deliverable at authoring scope.

## Post-generation review and targeted correction

1. **Generate.** Draft the foundation from the brief and sources. For a staged
   review, retain the raw draft separately before editing it.
2. **Review.** Compare the draft with the brief and its constraints. Open each cited
   source and verify the exact subject, claim and scope. Check that implementation
   statuses have the required evidence. Test whether the setting's institutions,
   livelihoods and everyday life follow naturally from its premises. For paired
   briefs, compare both the changed consequences and the details that should stay
   stable. Check for repeated stock plots and optional elements that crowd out the
   intended scope.
3. **Correct.** Update affected records and dependent details while retaining the
   material that passed review. Reclassify unsupported claims as proposals where
   the brief permits them, or as unresolved where evidence or a decision is missing.
   In a staged review, record changes, evidence and remaining questions alongside
   the raw draft.
4. **Revalidate.** Check the corrected result for source accuracy, causal consistency,
   preserved inputs, creative fit and the requested output format. Submit the
   reviewed result for director review. In single-response use, perform the same
   checks and return the reviewed result. In staged use, provide the raw draft or
   the review record separately when requested.

## Output

Return a single JSON object with exactly three top-level keys `metadata`, `domains`
and `validation`. Use the fields defined in the
[blank JSON authoring form](../../templates/world-foundation.template.json) and
the schema. Keep all seven domain keys and fill `WF-01.premise` and
`WF-01.player_experience`. A domain from `WF-02` through `WF-07` can be `{}` when
it falls outside the brief. Omit unused optional fields.

- Set `metadata.template_version` to `"1.0"`. Fill `id`, `name`, `mode`, `scope`
  and `content_status`. Give a Mode A draft a local ID and status
  `non-canonical reference`. Reuse a verified established ID in Mode B and use
  status `production draft`. When the Mode B world ID is unresolved, set `id`
  to `null` and record the missing identity in `validation.unresolved_questions`.
- Use objects with `id`, `name` and `description` for named entries. Add
  `based_on` as an array of relevant entry IDs or source locators when useful.
  Use the specialized object fields for laws, magic, claims, knowledge and features.
- Copy the brief's fixed input values into `WF-06.fixed_conditions` when supplied.
  Group further explanations under the existing schema fields. Keep the output
  language and length consistent with the brief.
- In `WF-05.facts_and_claims` use separate `classification`, `truth`, `approval`
  and `canonical_scope` fields. In Mode B, attach `source` to every confirmed
  claim. Use `WF-05.knowledge_and_beliefs` for holder-specific `claim_id` and
  `understanding` records. Preserve that distinction through review.
- In `WF-07.features`, return `intended_representation` as an array of levels.
  Include `evidence` and `evidence_scope` for actual status `implemented` or
  `validated`. Use `concept only` for Mode A features.
- Include four arrays in `validation` named `material_conflicts`, `assumptions`,
  `dependencies` and `unresolved_questions`. Use an empty array when a category
  has no material entries. Validate the reviewed JSON against the schema before
  delivering it. Review claims, references and causality separately.
