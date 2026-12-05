# Duskglass Straits downstream preservation register

The [previous complete Duskglass reference](../world-foundation-v1.1-pre-ownership/world-foundation.example.json)
preserves every source value and ID. The [revised reference](world-foundation.example.json)
owns the known world macro-map and the common navigation era. The material below
is a handoff for future lower-level examples, with existing local identities kept
as proposals. The [full audit](OWNERSHIP_AUDIT.md) covers the generic field inventory.

## Example records to carry forward

| Original draft path or ID | Destination and retained material | Inherited or referred world authority |
|---|---|---|
| `WF-03.routes` / `route:night-channel` | Transportation and affected regions own the route. In clear air ships use public night beacons. A failed charge sends them to the daylight convoy. Route geometry, endpoints at the harbor level, weather windows and distances remain to author. | `connection:duskglass-straits`, `law:real-dusk`, `agreement:open-signals`. The route remains declared in WF-06 as a planned outline. |
| `WF-03.facilities` / `facility:split-beacons` | Settlement registers the raised loading ledge and lower recutting workshop. Facility owns layout, charging work, lens testing, spare storage and operating rules. | `law:real-dusk`, `magic:glass-tending`, `resource:duskglass`, `climate:stalled-fog`. |
| `WF-03.livelihoods` / `livelihood:channel-freight` | Nation and Region expand freight economics. Settlement places perishable shipments on lit evenings and staple goods in daylight convoys. | `trade:duskglass-east` supplies the broad dependence, `connection:duskglass-straits` supplies strategic travel context. |
| `WF-03.resident_occupations` / `occupation:watch-lens-setter` | A Settlement or Facility assigns the role. An NPC can test the lens samples, lower the tally flag and deliver the usable lenses. Reusable profession data is optional if several settlements share it. | `magic:glass-tending` controls what can be tested and used. |
| `WF-03.daily_routines` / `routine:watch-board` | Facility owns the operational procedure. NPC owns deciding who reads the tally flag and posts departure availability at dusk. Separate role assignment and actual schedule. | The hard charging condition and transit visibility still hold. |
| `WF-03.settlements` / `settlement:widemark` | Region and Nation declare Widemark at its appropriate scale. Settlement detail preserves the harbor, spare-lens lift, beacon work and local work allocation. | `nation:beacon-coast`, `region:duskglass-channel`, `agreement:open-signals`. The world record does not require Widemark to exist. |
| `WF-03.technology`, foundational resource distribution and climate | Region places the exposed western ledge, mineral deposits and fog that sometimes closes both yards. Material/Technology owns the lens stone, cutting and shutter design. Facility owns which headland is used. | `resource:duskglass`, `climate:stalled-fog`, `law:spent-light`. |
| Old `magic:glass-tending` methods and `magic:split-flash` | Academy/Institution owns the apprenticeship and practice drills. Skill/Equipment can define preparing the lens, setting it in the shutter frame and dividing a single release into two weaker patterns. | `magic:glass-tending`, `law:real-dusk`, `law:spent-light`. No duplicating or reheating charge. |
| `institution:watch-college` | Institution owns the Watch College's roles, tide-reading lessons and spare-lens inspections. Settlement/Facility owns each site. | Practical effects of `event:open-beacons` and `agreement:open-signals`. |
| `convention:open-signals` details and harbor fees | Nation and participating port authorities own enactments. Reserved patterns, conditions for split flashes, harbor taxes and enforcement are jurisdiction or treaty implementation detail. | `agreement:open-signals` is the one shared-level commitment. Its reserved rules can be referred to from downstream law without copying the whole agreement. |
| Culture, observance and `WF-02.celestial_systems[].calendar_system` | Culture and Nation own local calendars and usages. Preserve the morning watch-list publication, seasonal tide tables, open versus closed apprenticeship and ordinary lamps left out when visitors are expected. | The sky and seasons are natural limits, `religion:lamplighter` carries doctrine and `language:three-flash` is the shared signaling register. |
| Apprentice entry in `WF-05.knowledge_and_beliefs` | NPC initial knowledge preserves the apprentice's belief about the first light and listening after recutting glass. A future authored NPC may have a stable identity and other affiliations. Acquired memory belongs to runtime. | `claim:voices-in-lenses`, `myth:the-waiting-light`. A collective belief also remains separately in `WF-05`. |
| Old watch board feature / original first season | Facility, NPC and presentation author the watch board under their own scope. A first-season settlement brief can use this archived material for a limited slice. | The world example retains the treaty era and only a map-level representation concept. |

## Concepts reserved for downstream template design

- Define occupations separately from rank, office, nobility, dynasty or family
  affiliation, membership and personal activities. Nation sets offices and class
  rules. Faction sets ranks and organizational affiliation. NPC owns the person's
  assignments, lifestyle and schedule.
- Culture and appropriate local owners can support festivals, rites of passage,
  kinship, education, attitudes to magic or death, literature, music, architecture,
  clothes, cuisine, hospitality and taboos. Region and Settlement own expressions
  at their scale; character and equipment templates can refer to those patterns.
- Region and ecosystem own population, food webs, seasonal activity and deposits.
  Transport owners handle route geometry, access and infrastructure. Nation owns
  laws, economic policy and currency circulation. Settlements and shops own market
  profiles. Actual prices, stock and transactions belong to simulation.
- World lore and owner templates can retain a discovery, secret or historical
  mystery without choosing a protagonist, inventing an NPC memory or dictating
  the quest that reveals it. Narrative and Event will handle the detailed version.

## Foundational-family handoffs

The [ownership-pass snapshot](../history/world-foundation-v1.1-ownership.snapshot.json)
also preserves the exact intermediate records. The new world outline declares
`magic:glass-tending` for a future detail job.

| Detail owner | Material retained for further authoring | Applicable foundation |
|---|---|---|
| Magic System | Trace the quarry origin, natural-twilight energy source, prepared lens access, practitioner training and the use of an adjustable opening. The charge is finite. Work out reliability, activation and the failed charge response in the system's own record. | `law:real-dusk`, `law:spent-light`, `resource:duskglass`, outline `magic:glass-tending`. |
| Skill / Equipment | A shutter technique divides one charge into a shorter signal or two weaker ones; lens and vane design determine how that is done. | System definition once authored; no extra charge, reheating or reversal of the governing laws. |
| Species | Frillfolk low-light perception, adult frill development over several years, and fresh-water care. A shared inherited constraint stays on the World Foundation outline. | `species:frillfolk`; cultural affiliations and regional distribution are separate. |
| Culture, Religion and Language | World-facing associations remain. Details include open versus closed training, daylight navigation traditions, ordinary window lamps, and how the three-flash register is taught or used locally. | Major group outlines, doctrines and the common signal chart; no implied personal affiliation. |
| History and Narrative | The old event mentioned the stamped first common chart and the deliberations that preceded adoption. History can define the evidence and chronology, and Narrative can use it in a discovery. | `event:open-beacons`, `era:common-watch`, `agreement:open-signals`. |
| Deity and Metaphysical detail | Preserve divergent interpretations of a possible Lamplighter and voices in charged lenses. A later deity or religion record can present attributed traditions and any verified effects. | `claim:voices-in-lenses` stays unresolved and is distinct from the collective belief. |
