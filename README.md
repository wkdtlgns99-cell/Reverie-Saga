# Reverie Saga

AI-produced graphical turn-based RPG with a persistent world and real-time 3D pixel art planned for release.
The current prototype runs deterministic Python rules with SQLite save, recovery and replay. It includes a bounded Unity village, supply quest, authored ambush and dungeon combat, alongside Tk and NPC dialogue experiments. [Current status](BACKLOG.md)

## Start here for a project review

1. [Game structure in seven areas](docs/GAME_STRUCTURE_GUIDE_EN.md) and the [Korean game summary](GAME_SYSTEM_SUMMARY_KO.md) explain the whole game at a glance.
2. [Master game architecture](docs/MASTER_GAME_ARCHITECTURE.md) defines the product direction. [Engine architecture v2.6](docs/ASTRA_ENGINE_ARCHITECTURE_PROMPT_v2.6_AI_PRODUCED_RPG_EN.md) defines engineering boundaries.
3. [Backlog](BACKLOG.md) records implementation and verification status. [Session handoff](SESSION_HANDOFF.md) provides recent changes and history.
4. [Unity play guide](clients/unity/README.md) covers the current prototype. The [rendering and loading plan](docs/RENDERING_AND_ASSET_LOADING_PLAN.md), [AI asset production catalog](docs/AI_ASSET_PRODUCTION_CATALOG.md) and [URP migration draft](docs/work_orders/RS-PRESENT-URP_MIGRATION.md) cover the planned presentation and next implementation. [Asset sources](docs/ASSET_LIBRARY.md) identify local-only art.

The current Built-in Unity prototype uses 2D pixel characters in a walkable 3D village and renders one verified same-map ambush from the fixed right-oblique camera. The target is modular 3D field characters and environments with real-time pixel rendering and 2D dialogue portraits. URP is the planned Unity renderer. The migration and generalized same-map combat across generated regions are pending.

## Runtime

Commands run from `C:\Reverie Saga` in PowerShell. Reuse local `.venv`;for another computer
follow [workstation setup](docs/WORKSTATION_SETUP.md). Git excludes tools,licenses,keys and private saves.
Validated host:CPython3.13.12 x64,Tk8.6;Ruff/mypy target3.12syntax,not tested3.12runtime support.

Fresh environment only:
```powershell
python -m venv .venv
.\.venv\Scripts\python.exe -m pip install --require-hashes -r requirements-dev.lock
$env:PYTHONPATH = "$PWD/src"
```

## Play the prototype

Basic Tk room:
```powershell
$env:PYTHONPATH = "$PWD/src"
.\.venv\Scripts\python.exe -m app.client --working tmp/client/game.sqlite
```

A new path creates a game;an existing path resumes it. WASD/arrows/buttons move;stand beside
doors/enemies/NPCs to interact. Rest restores stamina,not HP. Add `--scenario harbor` or
`--scenario grove` with a separate working path for the other embedded rooms.

In Tk,press Return or keypad Enter while editing the wait-time field to run the existing wait action.
The accepted range remains1–16game seconds;invalid input keeps the current progress.
Repeated identical invalid-text errors occupy one adjacent log entry,so they do not evict gameplay history.

Approved harbor quest+NPC memory:
```powershell
$taskDialoguePin=(Get-Content -LiteralPath content/dialogue/harbor-memory-v1.sha256 -Raw).Trim()
.\.venv\Scripts\python.exe -m app.client --working tmp/client-harbor-memory/game.sqlite --scenario harbor --quest-catalog content/dialogue/harbor-memory-v1.json --quest-sha256 $taskDialoguePin --npc-memory
```

| Control / state | Behavior |
|---|---|
| Quest | Accept→defeat→report→one favor;ordinary turns use prepared approved text without API calls |
| NPC memory | Full/recent conversation inspection;reported evidence remains distinguished from direct observation |
| Slot info | Preview saved metadata;current stats/retry remain current |
| Save/load | slot01..slot08;load creates a private branch and clears later display history. Resume using displayed working path and original scenario/catalog/memory selectors |
| History/retry | Latest200lines,not persisted display history;exact retry does not repeat gameplay or narration |
| Close | Drains accepted work;SQLite/session remains owned by worker thread |

Tk history follows new output while at the bottom. Scroll up to keep reading the same
retained record as messages arrive;evicted records yield to the oldest remaining record.
Click `최신 기록으로` beside the history heading to return to the bottom and follow new output.
Loading a save resets history and returns to the latest output.

Tk also offers **이전 저장 정보** and **이전 저장 불러오기** for the selected slot
(QT-F89). Preview keeps the current game unchanged;explicit previous loading continues
in a separate working file and preserves both saved generations. Missing or damaged
previous saves report an error without falling back to the latest save.
[Evidence](docs/reviews/QT-F89_EXECUTION_2026-10-30.md).

In compact Tk windows,the map and controls share a scrollable region while status,
working-path information and history remain below it (QT-F90). Use the play-region
scrollbars or mouse wheel to reach controls;history scrolls independently. Wait-time
and slot fields keep their own wheel behavior. Basic/reach-mode geometry is qualified
at900x600and900x768on the current PC,not final renderer/device UX acceptance.
[Evidence](docs/reviews/QT-F90_EXECUTION_2026-10-30.md).

In NPC-memory modes,selected-slot information also compares that slot's memories with
the current game:shared,current-only and saved-only conversations,with their actual times.
Differences describe save/branch history,not NPC forgetting;received reports remain distinct
from witnessed events. Inspection does not load a branch or advance the game.

Successful harbor NPC conversations include committed activity counts in the action log.
They use the restored save's current state;exact command retries do not repeat the line.
The bounded return/report/save/restart route and its limits are recorded in
[QT-F25](docs/reviews/QT-F25_EXECUTION_2026-10-16.md).

## Unity graphical prototype

[Unity play/build/native verification](clients/unity/README.md):editor6000.3.25f1.
For the current world, use **Reverie → 현재 월드 보기 (읽기 전용)** in the Unity editor.
It refreshes the `--world-knowledge` working progress and shows local conversations and supply
quest status. [O4 verification](docs/reviews/RS-OWN-O4_EXECUTION_2026-11-07.md)
Choose **Reverie → 보급 의뢰 플레이** to accept the authored quest, collect two crates
and deliver them through the current working world. Close the Python game before confirming
actions in Unity. [Supply play verification](docs/reviews/RS-OWN-UNITY_SUPPLY_EXECUTION_2026-11-08.md)
Choose **Reverie → 마을 걷기** to walk the Mulbeodeul district using WASD or arrows.
Movement and time are committed to the current knowledge world. Close the walking window
before resuming the Python game or the supply panel. [Village verification](docs/reviews/RS-OWN-UNITY_VILLAGE_EXECUTION_2026-11-08.md)
Press **E** beside the merchant or courier to talk and confirm the authored supply quest
in the walking window. [Village supply verification](docs/reviews/RS-OWN-UNITY_VILLAGE_SUPPLY_EXECUTION_2026-11-08.md)
The market stall and shelf show the committed road status and actual stock.
[Market recovery verification](docs/reviews/RS-OWN-UNITY_MARKET_RECOVERY_EXECUTION_2026-11-08.md)
At the village entrance, **마을 밖 길목 전투 테스트** opens the existing turn-based encounter
on a temporary save. [Road combat verification](docs/reviews/RS-OWN-UNITY_ROAD_COMBAT_TRIAL_EXECUTION_2026-11-08.md)
No-selector Unity starts the approved harbor-memory preset in a catalog-pin-specific save directory;
explicit legacy/scenario/quest selectors preserve their existing modes.
Independent control/history scrolling is qualified at1101x506on the observed host.
Human UX,final art/camera/engine,gamepad,MIN-SPEC,portable standalone and other-device acceptance remain open.

## First quest / prepared Gemini dialogue

[CLI workflows](docs/CLI_WORKFLOWS.md) contain key loading,explicit preparation,offline review/approval/
compilation,NPC context,query export/check/comparison and plan-based generation.
Legacy prepared-content play needs no key/network. New generated preparation content stays NEEDS_REVIEW until actual director approval;
existing games retain their content pins. [Current qualification limits](BACKLOG.md#qt-f07-deferred-qualification).

## Persistent own-assistance mode

The optional `--npc-assistance-memory` child requires the complete `--npc-memory
--npc-cycle --npc-aid --npc-supply-aid --npc-call-aid --npc-patrol --npc-talk-pause
--npc-quest-patrol --npc-call-pause --npc-ready-patrol --npc-reach-aid` chain and the
approved harbor quest catalog arguments used above. Both `app.client` and
`app.engine_bridge` accept it. Use a separate working path such as
`tmp/harbor-assistance-memory/game.sqlite`;existing saves are never migrated or repinned.
Talk,activity and slot inspection show the NPC's cumulative own gate-assistance count
and latest4actual causes even after checkpoint-only compaction. Retained-event history
remains a separate bounded view. This mode adds factual memory,not new aid behavior.
[Contract](docs/work_orders/QT-F97_PERSISTENT_ASSISTANCE_MEMORY.md).

## Fixed development world, supply and live conversation

Run the opt-in graphical slice from this checkout:

```powershell
$env:PYTHONPATH = "$PWD/src"
.\.venv\Scripts\python.exe -m app.client --world
```

The same stored world has6continents,6countries and12major cities. Map clicks inspect
places;road buttons/Left-Right while the road has focus walk one metre per recorded second.
Default progress is `tmp/world-transport-play/game.sqlite`;save/load uses slot01.
Earlier social/conversation/supply-only progress remains at its original separate paths and pins.
Idle,map,inventory and offer consideration advance one game second per ten real seconds;
ESC pauses. Movement/confirmed interactions advance their recorded duration.

**마차·선박** shows adjacent boarding terms and explicit confirmation:public fare0,carriage5m/s
on roads,ship8m/s on sea routes. The world map only inspects places. Journeys process bounded
time summaries while keeping actual distance/time and world supply results. A checkpoint
problem stops movement;choose waiting,continuation after clearance,or physical return.
Waiting never silently resumes. ESC holds further segments;restarting an active journey
requires explicit continuation. Local NPC/actions are unavailable in transit. Failed/uncertain
storage or display acknowledgement retries the same command/duration,not a newly planned trip.
Current-host visible Tk and SQLite carriage plus longest sea route used 35 commands and
93,851 game seconds. Three post-optimization runs took 11.4011–11.5649 s, with a maximum
advance request of 0.4881 s. The current host met the 30 s journey and 2 s segment targets.
[Transport performance evidence](docs/reviews/RS-PLAY-001I-PERF_EXECUTION_2026-11-07.md)

**종족·세력 관계** opens nonmodal identity,city reputation and public diplomacy inspection.
The retained social catalog defines6ancestries,6national and12city groups,and48resident
identities. Choose ancestry/citizenship(or none) once with explicit confirmation;they do not
replace personality or earned reputation. Confirmed protest costs5game seconds and changes
local/national reputation by-15/-5;reconcile costs10seconds,repairs negative scores by5/1
up to0,and preserves positive merit. A real supply delivery adds20/5once in its same COMMIT.
National diplomacy and earned local/national scores govern entry/new-contract access at<=-30;
existing cargo and return from a road remain usable. NPC context includes actual social facts.
The same-action retry retains command identity after storage/presentation failure. This
initial social slice does not implement interstate wars or a general trade/combat economy.

At game30seconds the starting city's supply route is disrupted;market stock reaches0at90.
Use **주민의 제안**:confirm the merchant's request,collect one crate twice from the courier,
then deliver both to the merchant. Repair consumes the cargo and pays5gold once from the
city treasury. Consideration is nonmodal;confirming after the deadline630rejects the action.
**거래 반영 재시도** preserves the confirmed command after an uncertain save/acknowledgement.
Inventory and resident activities show actual saved state. Tests vary supported incidents
with deterministic seeds without regenerating the world or calling an AI provider.

For the authored supply quest, launch `python -m app.client --world-authored` from the same
environment. The quest opens after one game second. Select **보급 의뢰 대화**, accept the
merchant's request, collect two crates from the courier and return them to the merchant. Each
step asks for confirmation. The merchant thanks you after the delivery commits.

The authored slice saves separately in `tmp/world-authored-supply-play/game.sqlite` and starts
with AI dialogue off. Add `--npc-ai` to enable it on the same save. If generation fails, open
**보급 의뢰 대화** to continue. If you reopen offline with unfinished recorded speech, use
**저장된 대화** → **말 계속하기** to finish it. [Verification](docs/reviews/RS-OWN-O1_EXECUTION_2026-11-06.md)

Run `python -m app.client --world-knowledge --npc-ai` to try NPC knowledge and rumor retention.
Use the ordinary **주민과 대화** box. The addressed resident interprets the speech using their
disposition and current situation. An accepted reply scores the speech from 0 to 3 and can select
an exact quote to repeat. The first other resident learns it after 10 game seconds, with one more
resident every 10 seconds in the same city. The quote has its original source and remains unverified.

Each resident keeps 32 recent exchanges and up to 8 older positive-score memories. A real supply
delivery remains available as the merchant's own observation. The profile saves separately in
`tmp/world-knowledge-play/game.sqlite`. Omit `--npc-ai` for authored play with no new AI judgment.
Previously accepted rumors still use game time. [Knowledge verification](docs/reviews/RS-OWN-O2_EXECUTION_2026-11-06.md)

The same profile has an end-to-end merchant and courier regression. A false claim about the
route can reach the merchant as a rumor while the route is still blocked. Confirming delivery
of both crates actually repairs it. The authored route completes with AI off or with an AI
timeout. [Two-resident quest verification](docs/reviews/RS-OWN-O3_EXECUTION_2026-11-07.md)

**주민과 대화** opens a nonmodal resident selector,free-text input and saved own transcript.
Submitting speech records its duration once;AI waiting adds no game time. ESC holds further
speech segments and reply acceptance. After restart,use **말 계속하기** for an unfinished
utterance. On response failure,use **응답 다시 요청** or **답 없이 계속**;already heard words
remain. **응답 요청 취소** stops the owned request;**처리 재시도** resolves uncertain save/ack
without repeating speech or generating a second reply. A proposed supported action shows
actual terms and **조건을 확인하고 실행**;unconfirmed prose transfers no money/items.

Runtime loads the primary key from `GEMINI_API_KEY_1` (legacy alias `GEMINI_API_KEY`),then
`GEMINI_API_KEY_2` and `_3`,from the environment or this checkout's ignored `.env`.
Only provider429advances to the next key;all limited is an explicit error. Each explicit
generation job starts at key1 and tries each configured key at most once. Authentication,
timeout,bad output and cancellation stop immediately. Preparation defaults remain60s;
runtime has no artificial gap,no paid fallback and records each attempt in ignored
`tmp/gemini-runtime-profile`. Never commit credentials or private progress.

Live qualification on the current host accepted two personas,own-memory recall after
restart and a supported action proposal. Earlier four calls10.9–21.3s;two miss the15sTARGET.
Later two social-context calls5.885/1.687s passed that target;small samples are not a latency guarantee.
Approved2026-11-05 product direction is a complete authored base game with optional free-form
dialogue;commercial API payment/access remains HOLD. This prototype's development-key path
does not establish the complete base campaign or a shipping payment design.
[Direction and next ownership review](docs/PRODUCT_DIRECTION_2026-11-05.md).
Local2D exploration,broader social mechanics and final native/device/
release qualification remain open. Existing saves retain pins;no silent migration.
[Conversation completion contract](docs/work_orders/RS-PLAY-001G_UI_COMPLETION.md).

## Verification

Changes to the 3D model, motion or weapon binding require the [motion acceptance gate](docs/RENDERING_AND_ASSET_LOADING_PLAN.md#3d-motion-acceptance-gate). The local Unity command and asset requirements are in the [Unity guide](clients/unity/README.md).

Unity **저장 관리** opens a dedicated slot01–08 panel with current/previous save
inspection and explicit previous-save loading. Overwriting a valid slot retains one
previous save. Loading either version continues in a private working branch and preserves
both source files;corrupt latest saves never trigger automatic fallback. Inspect the
previous version,then choose **이전 저장 불러오기** when recovery is wanted. Missing or
invalid backups report their own errors. The panel blocks movement keys while polling
continues;Escape closes it. Selection and panel mode survive load/reconnect.
[Contract](docs/work_orders/QT-F39_SAVE_MANAGER_RECOVERY.md).

QT-F28 adds an explicit harbor NPC work mode. It prepares one communal supply at logical
seconds4/8/12,then stops at capacity3. Travel/combat time counts;wall time does not.
Talk shows committed stock;NPC activity and slot preview remain read-only. No player inventory
or extra quest reward is granted. Existing modes/saves are never upgraded.

```powershell
$questPin = (Get-Content content/dialogue/harbor-memory-v1.sha256 -Raw).Trim()
$env:PYTHONPATH = "$PWD/src"
.\.venv\Scripts\python.exe -m app.client --scenario harbor --working tmp/npc-work/game.sqlite --quest-catalog content/dialogue/harbor-memory-v1.json --quest-sha256 $questPin --npc-memory --npc-work
```

Use a fresh work path;an older memory save intentionally rejects with UNSUPPORTED_RULESET.
[Work contract](docs/work_orders/QT-F28_NPC_PROVISIONS.md).

QT-F40–44 adds a separate optional supply-cycle mode. In the command above use a fresh
`tmp/npc-cycle/game.sqlite` and replace `--npc-work` with `--npc-cycle` (keep `--npc-memory`).
The NPC uses one communal supply every10 logical seconds and prepares one every4 up to3;
at a tie it uses before preparing. Player rewards are unchanged. The latest four actual own
work memories and cumulative counts persist across checkpoint,save/load and reconnect.
Talk/activity show those stored anchors;slot previews explicitly label saved memories.
The header shows the selected mode. Old work/memory saves retain their original identities;
cycle mode rejects them unchanged. [Batch contract](docs/work_orders/QT-F40_44_NPC_CYCLE_BATCH.md).

QT-F45 cycle-mode slot previews also compare current/saved own work memories by actual
causal source and within-wake sequence. Common/current-only/saved-only groups preserve both
consume/prepare actions at a tied second. Each snapshot retains only its latest four own
actions;the view labels that scope and cumulative totals. Missing entries do not prove an
action never occurred or that the NPC forgot. Current/previous previews remain read-only.
[Comparison contract](docs/work_orders/QT-F45_CYCLE_SLOT_MEMORY_COMPARISON.md).

QT-F46 cycle-mode conversations also recall the newest persistent player quest statement:
the heard promise or received completion report,with its original game time. Enemy defeat
alone does not become a received report or eyewitness memory. Restoring an older save
selects that branch's memories;retry adds no duplicate context. This reuses existing
committed anchors without another player-memory replay or live API call.
[Recall contract](docs/work_orders/QT-F46_CYCLE_PLAYER_MEMORY.md).

QT-F49 cycle-mode talk additionally recalls verified answered player calls after the
previous retained conversation. It counts all confirmed replies in that range and shows
the latest three request/reply times through one isolated replay. A compacted save with
no retained call events reports that limit even when its cumulative reply count is nonzero.
Retry adds no duplicate recall. [Call contract](docs/work_orders/QT-F49_CYCLE_CALL_RECALL.md).

QT-F50 cycle-mode talk also summarizes confirmed supply preparation/use counts since the
previous retained conversation. The comparison uses committed counter snapshots in that
same verified replay;the recent-four detailed memories remain separate. Without a previous
retained talk,the summary explicitly starts at the source checkpoint and never attributes
older counter values to that range. [Change contract](docs/work_orders/QT-F50_CYCLE_RETURN_CHANGE.md).

QT-F47 cycle-mode **NPC 활동 기록** keeps those persistent supply memories and also shows
the selected save segment's latest eight bell/reply events,verified through one isolated
replay. It labels the source checkpoint boundary;missing retained events are never rebuilt
from cumulative counters. Inspection advances no time and preserves source files/retry.
[Activity contract](docs/work_orders/QT-F47_CYCLE_SELF_ACTIVITY.md).

QT-F48 extends cycle-mode activity inspection with the actual player-call/response links:
the total verified responses in the retained segment and their latest three request/reply
times. These details survive eviction from the mixed eight-event list and are not reset
by a conversation. Checkpoint-only history never reconstructs missing calls from counters.
The same single isolated replay verifies all activity sections;inspection remains read-only.
[Call-link contract](docs/work_orders/QT-F48_CYCLE_CALL_LINKS.md).

QT-F29 work-mode dialogue also recalls the NPC's verified production since the previous
retained conversation. Work is collected separately from frequent bell events,so those
events do not hide production. Only actual retained facts are recalled;missing earlier
history is labeled as the current saved segment. Same-turn production is included once;
retry adds no duplicate recall. This adds no new save/rules/wire format or live API call.

QT-F30 adds answered-player-call recollection to that same work-mode return dialogue.
It follows actual request→echo→response event identities,shows the range's confirmed
response count and most recent3,and survives save/load/reconnect. Frequent periodic bells
cannot hide these calls;missing checkpoint history is never reconstructed from counters.
Work and call context share one verified replay. [Contract](docs/work_orders/QT-F30_NPC_CALL_RECOLLECTION.md).

QT-F31 return context also selects the newest persistent player statement:the heard quest
promise or received completion report,with its original time. Objective enemy defeat alone
does not become a received report or eyewitness memory. These existing CORE anchors survive
retained-trace truncation;work/call evidence keeps its explicitly retained-history boundary.
[Contract](docs/work_orders/QT-F31_NPC_PLAYER_MEMORY.md).

QT-F32 Unity **대화 크게 보기** expands NPC history within the existing window. The fixed
header button or Escape restores controls;movement keys are suppressed while reading.
This is local presentation only,preserving turns/save data and ongoing response polling.
[Contract](docs/work_orders/QT-F32_DIALOGUE_FOCUS.md).

QT-F51 keeps the controls,dialogue and save-manager panel opaque so world geometry cannot
show through its text. Panel size,scrolling and input behavior stay the same.
[Readability repair](docs/work_orders/QT-F51_PANEL_OCCLUSION.md).

QT-F52 Unity history keeps the retained text being read when new responses arrive.
At the bottom it follows new output;**최신 기록** returns there explicitly. Loading a
save resets history to the loaded branch. [Reading behavior](docs/work_orders/QT-F52_HISTORY_READING.md).

QT-F54 adds explicit `--npc-aid` with `--npc-memory --npc-cycle` and the approved harbor
catalog. After hearing the player's quest acceptance,the NPC opens the passage at its
next two-second wake until hearing the completion report. Closing remains available;
an active NPC may reopen at the next wake. The NPC uses its saved conversation evidence,
not unreported enemy defeats. Supply/reward rules and old modes remain unchanged.
This variant has distinct pins;use a new working save. Load/restart/retrieval retain it.
[Contract and verification state](docs/work_orders/QT-F54_NPC_GATE_ASSISTANCE.md).

QT-F59 adds supply-prioritized aid with `--npc-supply-aid` in both Python clients.
It requires `--npc-memory --npc-cycle --npc-aid` and the approved harbor content.
The NPC waits for at least2communal items at its prior action barrier before opening
the passage. This readiness condition spends no stock;the ordinary4/10supply cycle
continues. In a fresh down1/talk2source,stock reaches2at8and the NPC opens at10;
ordinary consumption at10leaves1. Same-barrier preparation is considered at the next
wake. New mode/save identity;select a fresh working path rather than repinning saves.
Unity accepts `REVERIE_UNITY_NPC_SUPPLY_AID=1` with the same parent flags;unset/0keeps
prior modes,invalid values reject before creating a Brain/save. Its default path is
`tmp/unity-play/harbor-cycle-supply-aid/<catalog-pin>/game.sqlite`.
[Contract/status](docs/work_orders/QT-F59_NPC_SUPPLY_AID.md).

QT-F56 aid-mode **NPC 활동 기록** appends confirmed gate openings from the selected
retained save segment:total count and latest3actual NPC assistance facts,oldest first.
Bells and player-opened gates do not establish assistance. Loading an earlier branch
restores its records;compacted-away events are explicitly unavailable. This uses the
same verified read-only replay and adds no permanent memory or save field.
[Contract/status](docs/work_orders/QT-F56_NPC_ASSISTANCE_HISTORY.md).

QT-F58 aid-mode ordinary talk recalls only actual NPC openings after its previous retained
conversation(or explicit checkpoint),with total and latest3details. Same-talk wake
assistance is included;retry does not repeat it. Current local qualification:347affected Python checks,216native checks,13source-preserving
save readbacks and a fresh Windows build pass;standalone/release acceptance stays held.
[Contract/status](docs/work_orders/QT-F58_ASSISTANCE_RECOLLECTION.md).

QT-F33 work-mode **NPC 활동 기록** keeps a separate retained production section after
the unchanged mixed recent8activities. Repeated bells cannot hide verified work4/8/12;
the final line shows current committed stock. A compacted checkpoint may retain stock
without old work events:the display states that limit instead of inventing history.
Inspection shares one isolated replay,advances no time,and preserves saves/retry identity.
[Contract](docs/work_orders/QT-F33_NPC_WORK_INSPECTION.md).

Use the applicable order for affected tests;shared CORE changes require full regression.
QT-F99 reduces redundant scalar dispatch in canonical selection without skipping key
validation or replay. Source-proven direct/framed dense264-command activity/talk pairs
retain exact outputs/persisted data;current-PC medians improve0.7–4.0percent to4.25–4.51s.
The2sTARGET remains OPEN;these samples do not qualify other devices or MIN-SPEC.
[Scope and measured evidence](docs/reviews/QT-F99_EXECUTION_2026-11-03.md).
The later paired reach-mode remeasurement found exact output and save parity, with
current 264-command medians of 8.43–9.55 s across the direct and framed paths.
[Remeasurement](docs/reviews/QT-F99_EXECUTION_2026-11-03.md#paired-remeasurement-after-the-transport-optimization)
The environment setup below applies to all commands,including both import checks.
```powershell
$env:PYTHONPATH = "$PWD/src"
$env:PYTHONHASHSEED = '0'
$env:PYTHONUTF8 = '1'
.\.venv\Scripts\python.exe -m ruff check src tests
.\.venv\Scripts\python.exe -m ruff check --config ruff-quality.toml src tests
.\.venv\Scripts\python.exe -m ruff format --check src/orchestration/turn.py src/contracts/encounter.py src/engines/encounter.py tests/replay/test_encounter.py src/contracts/client.py src/app/client.py src/app/client_session.py src/app/client_worker.py src/app/client_text.py tests/integration/test_client.py tests/unit/test_client_text.py tests/unit/test_engineering_rules.py
.\.venv\Scripts\python.exe -m mypy --no-native-parser
.\.venv\Scripts\python.exe -c "from importlinter.cli import lint_imports_command; lint_imports_command()" --config pyproject.toml --no-cache
.\.venv\Scripts\python.exe -c "from importlinter.cli import lint_imports_command; lint_imports_command()" --config .importlinter-runtime.toml --no-cache
New-Item -ItemType Directory -Path .pytest_cache -Force -ErrorAction Stop | Out-Null
if (-not (Test-Path -LiteralPath .pytest_cache -PathType Container)) { throw 'Pytest temporary parent is not a directory' }
.\.venv\Scripts\python.exe -m pytest -q --basetemp .pytest_cache/local-run
```

Shared imports include TYPE_CHECKING;runtime imports exclude it. Both checks are required.
Pytest uses `--capture=sys` from pyproject.toml. Keep this default for Windows Tk tests:
descriptor capture replaces native standard handles between test phases and reproduced
false missing-Tcl-file errors. Python output remains captured;subprocess checks capture their
own output explicitly. Do not retry,skip,copy Tcl libraries or override with `--capture=fd`.
Root-cause evidence:[RS-TK-001](docs/reviews/RS-TK-001_EXECUTION_2026-10-16.md).
Source mode uses PYTHONPATH;the project is not an installable package.
[CI](.github/workflows/checks.yml) owns the exact named boundary selection;
[enforcement map](docs/ENGINEERING_ENFORCEMENT.md) distinguishes active/deferred guards.
For a broader local boundary run:
```powershell
.\.venv\Scripts\python.exe -m pytest -q tests/unit/test_engineering_rules.py tests/integration/test_client.py tests/integration/test_save_slots.py tests/integration/test_durable_turn.py --basetemp .pytest_cache/local-boundaries
```

## Navigation

| Need | Read |
|---|---|
| Agent/session entry | [AGENTS](AGENTS.md)→[rules](ENGINEERING_RULES.md),[handoff](SESSION_HANDOFF.md),[backlog](BACKLOG.md) |
| Product/architecture | [MASTER](docs/MASTER_GAME_ARCHITECTURE.md),[engineering prompt](docs/ASTRA_ENGINE_ARCHITECTURE_PROMPT_v2.6_AI_PRODUCED_RPG_EN.md),[numbered structure](docs/GAME_STRUCTURE_GUIDE_EN.md) |
| Task contracts/evidence | [order template](docs/prompts/SOL_CODING_WORK_ORDER.md),docs/work_orders/,docs/reviews/ |
| Human progress | [Korean companion](GAME_SYSTEM_SUMMARY_KO.md) |
| Past commands/results | [README snapshot](docs/history/README_2026-10-16.md);historical instructions are non-operative |

## PR09 Integration

Preserve the courtyard room and its V1 rules/save identity through the shared current layout path.
Original [room evidence](docs/reviews/QT-F02_ROOM_BINDINGS_2026-10-15.md) and
[Unity evidence](docs/reviews/QT-F02_UNITY_SELECTION_2026-10-15.md) remain historical;
[PR08 repair](docs/reviews/PR08_CI_REPAIR_2026-10-16.md) records current integration acceptance.

### Opt-in answered-call support (QT-F65)

Add `--npc-call-aid` to the existing Python memory/cycle/aid/supply-aid flags.
With the Unity approved harbor preset,set `REVERIE_UNITY_NPC_CYCLE=1`,
`REVERIE_UNITY_NPC_AID=1`,`REVERIE_UNITY_NPC_SUPPLY_AID=1` and
`REVERIE_UNITY_NPC_CALL_AID=1` (work mode unset/0). Invalid values reject before
startup. The NPC may open the passage after an actual answered call,including odd
seconds,when previously available communal stock is at least2and the NPC has heard
acceptance without a completion report. Support spends no stock;routine supply
preparation/consumption continues. The default Unity save directory is the distinct
`tmp/unity-play/harbor-call-aid/<catalog-sha256>/game.sqlite`;older mode saves retain
their pins and reject incompatible selection without overwrite. Existing bell action,
save format and wire envelope are reused. Fresh native/build qualification is deferred
under AWAY-001 while Computer Use remains stopped;Python verification is separate.


### Opt-in conversation-aware patrol (QT-F73)

Add `--npc-talk-pause` to the existing approved harbor memory/cycle/aid/supply-aid/
call-aid/patrol selection. An actual admitted conversation holds the NPC's current
position for that turn;the next actual wake without a conversation resumes ordinary
patrol. Rejected talk creates no lasting pause. Supply,aid and reward rules are unchanged.
This variant has distinct rules pins;use its own fresh working file rather than repinning
older saves. All seven prior modes keep their existing descriptors and behavior.
Unity source accepts `REVERIE_UNITY_NPC_TALK_PAUSE=1` with the same parent flags;unset/0
keeps the prior selection,other values reject before child/save creation. Its distinct
default directory is `tmp/unity-play/harbor-talk-patrol/<catalog-pin>/game.sqlite`.
Current Python/runtime scope is locally accepted with one2950PASSfull run;fresh native/build qualification remains
NOT_RUN under AWAY-001 while Computer Use is stopped.
[Contract and current evidence](docs/work_orders/QT-F73_TALK_PAUSE_PATROL.md).


### Opt-in quest-aware patrol (QT-F74)

Add `--npc-quest-patrol` to the approved harbor memory/cycle/aid/supply-aid/call-aid/
patrol/talk-pause selection,using a fresh working file. This variant waits at the original
work point until the NPC hears acceptance,patrols while its own acceptance remains
unreported,and returns home after hearing the completion report. Enemy defeat alone
cannot change its own knowledge. Talk holds that turn;an occupied home delays the return
until a later wake after the player leaves. Once home,it stays. Supply/aid/reward rules
and saved memory fields remain unchanged. Talk/activity show the derived current goal;
the plan does not invent historical movements or promise an arrival time.

The distinct feature is `quest.harbor-quest-patrol-v1`;all eight older modes retain their
rules identity. Incompatible saves reject without overwrite. Unity source accepts
`REVERIE_UNITY_NPC_QUEST_PATROL=1` with all parent flags and uses
`tmp/unity-play/harbor-quest-patrol/<catalog-pin>/game.sqlite`;unset/0keeps the prior
selection,other values reject before child/save creation. Current Python/runtime/source
scope is locally accepted with one3031PASSfull run;one2sactivity-target miss remains
recorded/global2sOPEN. Fresh Unity/native/build remains NOT_RUN AWAY-001.
[Contract](docs/work_orders/QT-F74_QUEST_PATROL.md);
[current execution](docs/reviews/QT-F74_EXECUTION_2026-10-27.md).


### Saved/current quest patrol plan preview (QT-F75)

In the existing quest-aware patrol mode,slot preview now labels the current plan and
the selected save's plan before the physical-position comparison. Equal positions can
have different heard quest knowledge;reported NPCs can still be waiting to return.
Previous-save inspection and loaded-branch reconnect retain their actual selected times.
The preview neither loads a save nor changes either source. Existing eight modes,
authoritative rules,pins,save format and wire are unchanged. Current Python/query scope
is locally accepted with42new in239affected plus static/CI31;unchanged F74engine full
3031is reused,not a new F75whole run. Fresh Unity/layout/build remains NOT_RUN AWAY-001.
[Contract](docs/work_orders/QT-F75_QUEST_PATROL_SLOT.md);[evidence](docs/reviews/QT-F75_EXECUTION_2026-10-27.md).


### Immutable validation cost experiment (QT-F76,ENV_BLOCKED)

Identity-proven None/bool/int omit redundant scalar sealing after the original depth
and legacy type-equality dispatch;Unicode/container/record/codec/field validation stays.
Three newly caught custom-metaclass regressions are repaired:baseline3PASS/first3FAIL,
repaired50new/235affected/31boundary PASS. Both Ruffconfigs/format55/strict251 PASS.
V2all9modes and actual saved-source direct/framed results/persisted bytes match baseline;
all superseded timings retained,no overall speedup/global2sclaim. Existing import checker
native startup remains Windows-policy blocked (ENV-001),not a source graph PASS.
One complete current regression:3123cases/3037PASS/86FAIL/0error/0skip in1452.18s. All86
failures are the existing dependency-checker native startup block;new50/replay-G07168
PASS,all359frozen inputs/index preserved. Required successful full/import qualification
remains unresolved;no skip/security/checker change or local acceptance.
[Scope](docs/work_orders/QT-F76_IMMUTABLE_LITERALS.md);
[actual evidence](docs/reviews/QT-F76_EXECUTION_2026-10-27.md).


### Answered-call patrol hold (QT-F77checkpoint)

Add `--npc-call-pause` after the existing quest-patrol parent chain to opt in. The NPC
holds its cell only during an actual answered call,then follows the existing quest goal
at the next actual wake;occupied targets still wait. No persistent pause or new save/IPC
schema. Distinct feature `quest.harbor-call-pause-v1` rejects incompatible existing saves.
Current82new in535related/31boundary/168replay-G07 and both Ruffconfigs/format57/strict253
PASS;old9stable outputs/persisted bytes remain exact. Required import/successful full
qualification remains ENV-001blocked;new-mode long-source performance is unverified.
Unity selection/verifier source prepared only,fresh native/build NOT_RUN AWAY-001.
The historical2026-10-27checkpoint paused development;the human resumed it2026-10-29.
[Checkpoint memo](docs/reviews/DEVELOPMENT_CHECKPOINT_2026-10-27.md),
[scope](docs/work_orders/QT-F77_CALL_PAUSE_PATROL.md),
[evidence](docs/reviews/QT-F77_EXECUTION_2026-10-27.md).


### Supply readiness before NPC patrol (QT-F80)

The explicit `--npc-ready-patrol` option requires `--npc-call-pause` and its entire
existing parent chain. Use a new `tmp/npc-ready-patrol/game.sqlite` working path;
older modes/saves keep their existing rules and intentionally reject cross-mode loading.
After hearing acceptance,the NPC prefers its original work point while the selected
gate is closed and its own support supplies are below the existing2-unit requirement.
Actual talk/call holds and occupied targets still apply. Supply production/use,aid cost,
quest rewards and logical time retain their existing rules. Newly prepared supplies in
the same POSTphase affect the next action decision,not an earlier read in that phase.
Talk/activity and saved/current next-action rows use each snapshot's own stock and gate.

Python qualification passes current792affected/31boundary/168replay-G07cases,old10mode
whole parity and actual new-mode7/264direct/framed query/source preservation. Native source
is prepared;fresh native execution/build is NOT_RUN AWAY-001. ENV-001required imports/
successful full remain unresolved,so status is IMPLEMENTED_ENV_BLOCKED.
[Scope](docs/work_orders/QT-F80_READY_PATROL.md),[evidence](docs/reviews/QT-F80_EXECUTION_2026-10-29.md).


### Previous conversation-end patrol plan (QT-F81)

In existing ready-patrol mode,talk adds the prior retained conversation-end next-action
projection beside the current one. Activity lists the latest two retained conversation-end
projections. These use each verified snapshot's own stock/gate/occupancy,not the current
state applied to history. They describe a committed conversation-end plan,not an executed
past action. A compact checkpoint with no retained conversations explicitly has no older
plan snapshots,even if its authoritative memory contains past talks. No new flag/save
format/state/pins/extra replay/IO/cache. Current362affected/35new/CI31/old10parity/
new11declared-row-only parity/actual original-source queries pass;native and ENV-001
required current import/successful full gates remain held (IMPLEMENTED_ENV_BLOCKED). [Order](docs/work_orders/QT-F81_CONVERSATION_PATROL_PLAN.md).


### Physical NPC passage assistance (QT-F82)

Add `--npc-reach-aid` to either client CLI with `--npc-ready-patrol` and all its parents.
Use a new working file (for example `tmp/npc-reach-aid/game.sqlite`);existing saves retain
their rules identity and are never repinned. Missing parent/non-bool API selections reject
`NPC_REACH_AID_CONTENT` before save/thread creation. The new identity is
`quest.harbor-reach-aid-v1`. The NPC needs prior committed stock of at least two and a
position adjacent to the passage;arrival during the same phase cannot qualify early.
Talk/activity and selected-save comparison describe each snapshot's actual position.
[Contract](docs/work_orders/QT-F82_REACH_GATE_AID.md),
[verification](docs/reviews/QT-F82_EXECUTION_2026-10-29.md).


Reach-mode answered calls also show the existing support plan labelled as current state
after the response (QT-F83). Exact retries produce no additional plan;the presentation
neither infers past failure reasons nor changes assistance timing or stored state.
[Contract](docs/work_orders/QT-F83_CALL_SUPPORT_FEEDBACK.md),
[evidence](docs/reviews/QT-F83_EXECUTION_2026-10-29.md).


### Verified-query conversion cost (QT-F84)

Checkpoint validation reuses freshly owned command conversion results within that one
operation,without persistent caches,skipping replay or truncating history. Paired12query
samples preserve complete outputs and SQLite dumps:mean1.845204->1.427486s,
max4.948312->3.726747s. All4long talk/activity samples still exceed the2sTARGET;
all12remain below the10sdeadline. This is measured improvement,not global latency or
minimum-spec acceptance. [Evidence](docs/reviews/QT-F84_EXECUTION_2026-10-29.md).

Reach-mode answered calls now also present the existing current next-patrol-step plan
(QT-F85),including occupied-target waits. This shares the current support snapshot and
neither promises a future event nor adds a replay/query/state change. Exact retries add
no plan. [Evidence](docs/reviews/QT-F85_EXECUTION_2026-10-29.md).

QT-F86qualifies the same12query samples below2s on the current host:maximum1.833s;
three extra repetitions of each formerly slow case also pass,maximum1.952s. Complete
outputs/storage remain identical;full3599PASS. This supersedes the F84sample misses,
not global history/device/minimum-spec performance. [Evidence](docs/reviews/QT-F86_EXECUTION_2026-10-29.md).

The Python player now identifies pending dialogue,activity,memory and slot inspections
(QT-F87). Readonly queries explain time/progress preservation;the actual result replaces
the pending text. Existing input/error/cancel/close handling remains active.
[Evidence](docs/reviews/QT-F87_EXECUTION_2026-10-29.md).

Reach-aid talk also recalls the support plan at the previous retained conversation end
(QT-F88);activity lists the latest two. Each projection uses its own verified stock,
NPC position and gate state. These describe past plans,not executed aid;compact saves
without retained conversation events explicitly lack older projections. Existing modes,
save formats and game rules stay unchanged.
[Evidence](docs/reviews/QT-F88_EXECUTION_2026-10-29.md).

Keyboard focus in the scrollable Tk play area now reveals the focused control on both
axes when needed (QT-F91). Native Tab/reverse-Tab traversal and Space activation retain
their existing commands. History,other windows and input editing remain independent.
[Evidence](docs/reviews/QT-F91_EXECUTION_2026-10-30.md).

In narrow Tk windows,Shift+mouse wheel scrolls the play region horizontally (QT-F92).
Ordinary wheel input still scrolls vertically;wait/slot inputs and history retain their
own wheel handling. Scrolling changes no game time or saved state.
[Evidence](docs/reviews/QT-F92_EXECUTION_2026-10-31.md).

Tk movement accepts WASD with Shift or CapsLock enabled (QT-F93). Ctrl/Alt combinations
do not issue movement commands. Arrow controls and native wait/slot/history input remain
unchanged. [Evidence](docs/reviews/QT-F93_EXECUTION_2026-11-01.md).

In reach-aid mode,NPC activity inspection also reports communal supplies prepared/used
since the latest retained conversation end (QT-F94). Without a retained conversation,
it explicitly starts at the source checkpoint;older cumulative totals do not become new
changes. Inspection advances no time and reuses its existing single verified replay.
[Evidence](docs/reviews/QT-F94_EXECUTION_2026-11-01.md).

In the optional persistent assistance-memory mode,slot inspection also summarizes current
versus saved cumulative help counts and the overlap of retained assistance anchors (QT-F98).
Current and previous slots use their own snapshots,including saves later than a rewound
current game. Each side keeps at most four anchors;absence on one side does not imply
that the NPC never helped or forgot. Inspection neither loads a save nor advances time.
[Evidence](docs/reviews/QT-F98_EXECUTION_2026-11-03.md).
