"""Exercise the registered dungeon world with a delegated test encounter."""

from pathlib import Path

import pytest

from app.world_catalog import AUTHORED_SUPPLY_SCENARIO, seeded_world
from adapters.sqlite_store import SqliteCommitStore
from app.headless import replay_runner, state_io
from app.world_combat_registry import combat_world_bundle
from app.world_dungeon_registry import dungeon_world_bundle
from app.world_session import world_checkpoint, world_command
from app.world_transport_registry import transport_world_bundle
from app.world_village_registry import village_world_bundle
from app.world_village_session import _upgrade, open_dungeon_world, open_knowledge_world
from contracts.replay import ReplayFixture
from contracts.turn import TurnCommitted, TurnRejected
from contracts.world_dungeon import DungeonAction
from contracts.world_time import WorldWait
from contracts.world_village import VillageStep
from domain.world_dungeon import DungeonRecord
from domain.world_dungeon_loadout import ELEMENTAL_SPELLS, LIGHTNING_ONLY, ORC, ORC_ENCOUNTER
from domain.world_travel import WORLD_ACTOR
from domain.world_village_layout import dungeon_blueprint
from tests.integration.test_world_knowledge import commit
from tests.integration.test_world_village import pipe, send
from domain.canonical import array_value, object_value


def test_dungeon_moves_and_uses_the_existing_turn_rules_across_reopen(tmp_path: Path) -> None:
    world, social, transport = seeded_world("3" * 64)
    path = tmp_path / "game.sqlite"
    scenario = AUTHORED_SUPPLY_SCENARIO
    args = (path, world, scenario, social, transport)
    with open_knowledge_world(*args, combat=True) as owner:
        for _ in range(4):
            commit(owner, VillageStep("right"))
        old = owner.snapshot()
    previous = path.read_bytes()
    with open_dungeon_world(*args) as owner:
        assert owner.working_path != path and path.read_bytes() == previous
        assert (
            tuple(row for row in owner.snapshot().components if not isinstance(row, DungeonRecord))
            == old.components
        )
        commit(owner, DungeonAction("enter"))
        action = world_command(owner.protocol(), DungeonAction("down"))
        rejected = owner.submit(action, attachment_id=owner.attachment_id).outcome
        assert isinstance(rejected, TurnRejected) and rejected.failure.code == "DUNGEON_WALL"
        assert owner.snapshot().tick == 5
        commit(owner, DungeonAction("left"))
        commit(owner, DungeonAction("up"))
        commit(owner, DungeonAction("engage"))
        snap = owner.snapshot()
        room = next(row.state for row in snap.components if isinstance(row, DungeonRecord))
        assert room.tile == (1, 2)
        assert room.combat.order == (WORLD_ACTOR, ORC)
        assert room.combat.bandit_hp == 3
        assert snap.tick == 8
    with open_dungeon_world(*args) as owner:
        assert owner.snapshot() == snap
        idle = world_command(owner.protocol(), WorldWait(1))
        result = owner.submit(idle, attachment_id=owner.attachment_id).outcome
        assert isinstance(result, TurnRejected) and result.failure.code == "DUNGEON_INSIDE"
        attack = world_command(owner.protocol(), DungeonAction("attack"))
        hit = owner.submit(attack, attachment_id=owner.attachment_id).outcome
        assert isinstance(hit, TurnCommitted) and hit.receipt.tick == 9
        assert owner.submit(attack, attachment_id=owner.attachment_id).outcome == hit
        commit(owner, DungeonAction("advance"))
        commit(owner, DungeonAction("attack"))
        commit(owner, DungeonAction("right"))
        commit(owner, DungeonAction("down"))
        commit(owner, DungeonAction("exit"))
        assert owner.snapshot().tick == 14
        room = next(
            row.state for row in owner.snapshot().components if isinstance(row, DungeonRecord)
        )
        assert room.tile is None and room.combat.bandit_hp == 0 and room.combat.player_hp == 4
        place = scenario.place_id
        old_bundle = transport_world_bundle(world, social, transport, scenario, knowledge=True)
        bundle = dungeon_world_bundle(
            combat_world_bundle(village_world_bundle(old_bundle, place), place),
            dungeon_blueprint(world, place),
            place,
            loadouts=True,
            spells=ELEMENTAL_SPELLS,
        )
        retained = owner.retained_segment()
        assert (
            replay_runner(
                ReplayFixture(
                    retained.checkpoint.core, retained.checkpoint.protocol, retained.trace
                ),
                bundles=(bundle,),
            ).run(retained.trace)
            == ()
        )


def test_actual_village_pipe_opens_dungeon_and_commits_player_attack(tmp_path: Path) -> None:
    path = tmp_path / "dungeon.sqlite"
    seed = "3" * 64
    with pipe(path, seed=seed) as streams:
        assert send(streams, 1, "dungeon", "enter")["error"] == "DUNGEON_GATE"
        for seq in range(2, 6):
            send(streams, seq, "step", "right")
        entered = send(streams, 6, "dungeon", "enter")
        room = object_value(entered["dungeon"])
        assert (room["x"], room["y"], room["orc_hp"], room["active"]) == (2, 3, 5, False)
        assert send(streams, 7, "dungeon", "up")["error"] == "DUNGEON_OCCUPIED"
        send(streams, 8, "dungeon", "left")
        send(streams, 9, "dungeon", "up")
        opened = send(streams, 10, "dungeon", "engage")
        assert send(streams, 10, "dungeon", "engage") == opened
        room = object_value(opened["dungeon"])
        assert (room["player_hp"], room["orc_hp"], room["order"]) == (5, 3, ("나", "오크"))
        assert send(streams, 11, "dungeon", "wait")["error"] == "DUNGEON_COMBAT_ACTIVE"
    with pipe(path, seed=seed) as streams:
        resumed = send(streams, 1, "inspect")
        assert resumed["dungeon"] == room and resumed["tick"] == 8
        for request, op in enumerate(("attack", "advance", "attack", "right", "down", "exit"), 2):
            end = send(streams, request, "dungeon", op)
            assert end["error"] == ""
        room = object_value(end["dungeon"])
        assert room["inside"] is False and room["orc_hp"] == 0
        assert (end["x"], end["y"], end["tick"]) == (5, 7, 14)


def test_pommel_is_saved_once_and_spends_the_orcs_separate_turn(tmp_path: Path) -> None:
    path = tmp_path / "dungeon.sqlite"
    seed = "3" * 64
    with pipe(path, seed=seed) as streams:
        for request in range(1, 5):
            send(streams, request, "step", "right")
        send(streams, 5, "dungeon", "enter")
        opened = send(streams, 6, "dungeon", "engage")
        opening = object_value(opened["dungeon"])
        assert (opening["weapon"], opening["pommel_damage"], opening["pommel_used"]) == (
            "짧은 검", 1, False
        )
        hit = send(streams, 7, "dungeon", "pommel")
        hit_room = object_value(hit["dungeon"])
        assert (hit["tick"], hit_room["orc_hp"], hit_room["player_hp"]) == (7, 2, 5)
        assert hit_room["pommel_used"] is True and hit_room["player_turn"] is False
        assert hit_room["last_action"] == "pommel"
        assert send(streams, 7, "dungeon", "pommel") == hit
        assert send(streams, 8, "dungeon", "pommel")["error"] == "COMBAT_WRONG_TURN"
    with pipe(path, seed=seed) as streams:
        resumed = send(streams, 1, "inspect")
        assert resumed["dungeon"] == hit_room and resumed["tick"] == 7
        skipped = send(streams, 2, "dungeon", "advance")
        room = object_value(skipped["dungeon"])
        assert (room["last_action"], room["player_hp"], room["player_turn"]) == ("stagger", 5, True)
        assert (room["x"], room["y"]) == (opening["x"], opening["y"])
        rejected = send(streams, 3, "dungeon", "pommel")
        assert rejected["error"] == "DUNGEON_SKILL_SPENT"
        assert (rejected["tick"], rejected["revision"]) == (8, skipped["revision"])
        won = send(streams, 4, "dungeon", "attack")
        assert object_value(won["dungeon"])["orc_hp"] == 0 and won["tick"] == 9


@pytest.mark.parametrize("spell", ("lightning", "ice", "fire", "wind"))
def test_spell_commits_damage_once_and_reopens_spent(tmp_path: Path, spell: str) -> None:
    path = tmp_path / "spell.sqlite"
    seed = "3" * 64
    with pipe(path, seed=seed) as streams:
        for request in range(1, 5):
            send(streams, request, "step", "right")
        send(streams, 5, "dungeon", "enter")
        assert send(streams, 6, "dungeon", spell)["error"] == "INVALID_COMMAND"
        opened = send(streams, 7, "dungeon", "engage")
        assert object_value(opened["dungeon"])["orc_hp"] == 3
        cast = send(streams, 8, "dungeon", spell)
        room = object_value(cast["dungeon"])
        spell_rows = tuple(object_value(value) for value in array_value(room["spells"]))
        assert (room["orc_hp"], room["player_turn"], next(row["used"] for row in spell_rows if row["id"] == spell), room["last_skill"]) == (
            1, False, True, spell,
        )
        assert cast["tick"] == 7
        assert send(streams, 8, "dungeon", spell) == cast
        assert send(streams, 9, "dungeon", spell)["error"] == "COMBAT_WRONG_TURN"
    with pipe(path, seed=seed) as streams:
        assert send(streams, 1, "inspect")["dungeon"] == room
        advanced = send(streams, 2, "dungeon", "advance")
        spent = send(streams, 3, "dungeon", spell)
        assert spent["error"] == "DUNGEON_SKILL_SPENT"
        assert (spent["tick"], spent["revision"], spent["dungeon"]) == (
            advanced["tick"], advanced["revision"], advanced["dungeon"],
        )


def test_swap_spends_exactly_one_turn_and_cannot_refresh_a_used_skill(tmp_path: Path) -> None:
    path = tmp_path / "dungeon.sqlite"
    seed = "3" * 64
    with pipe(path, seed=seed) as streams:
        for request in range(1, 5):
            send(streams, request, "step", "right")
        send(streams, 5, "dungeon", "enter")
        assert send(streams, 6, "dungeon", "equip:unknown")["error"] == "DUNGEON_WEAPON_UNKNOWN"
        assert send(streams, 7, "dungeon", "equip:sword")["error"] == "DUNGEON_ALREADY_EQUIPPED"
        assert send(streams, 8, "dungeon", "engage")["tick"] == 6
        send(streams, 9, "dungeon", "pommel")
        send(streams, 10, "dungeon", "advance")
        swapped = send(streams, 11, "dungeon", "equip:spear")
        room = object_value(swapped["dungeon"])
        assert (swapped["tick"], room["weapon_id"], room["player_turn"], room["orc_hp"]) == (9, "spear", False, 2)
        assert send(streams, 11, "dungeon", "equip:spear") == swapped
        assert send(streams, 12, "dungeon", "equip:hammer")["error"] == "COMBAT_WRONG_TURN"
    with pipe(path, seed=seed) as streams:
        assert send(streams, 1, "inspect")["dungeon"] == room
        send(streams, 2, "dungeon", "advance")
        assert send(streams, 3, "dungeon", "pommel")["error"] == "DUNGEON_SKILL_WRONG_WEAPON"
        send(streams, 4, "dungeon", "equip:sword")
        send(streams, 5, "dungeon", "advance")
        rejected = send(streams, 6, "dungeon", "pommel")
        assert rejected["error"] == "DUNGEON_SKILL_SPENT" and rejected["tick"] == 12


@pytest.mark.parametrize("profile", (1, 2, 3))
def test_old_dungeon_upgrades_with_its_pending_orc_turn(tmp_path: Path, profile: int) -> None:
    world, social, transport = seeded_world("3" * 64)
    scenario = AUTHORED_SUPPLY_SCENARIO
    place = scenario.place_id
    old = transport_world_bundle(world, social, transport, scenario, knowledge=True)
    combat = combat_world_bundle(village_world_bundle(old, place), place)
    legacy = dungeon_world_bundle(
        combat, dungeon_blueprint(world, place), place, loadouts=profile >= 2,
        spells=LIGHTNING_ONLY if profile == 3 else (),
    )
    io = state_io((legacy,))
    original = world_checkpoint(world, supply=scenario, social=social, transport=transport, knowledge=True)
    path = tmp_path / "old.sqlite"
    store = SqliteCommitStore.create(path, _upgrade(original, io, combat=True, dungeon=ORC_ENCOUNTER), io=io)
    store.close()
    args = (path, world, scenario, social, transport)
    with open_dungeon_world(*args, migrate=False) as owner:
        for _ in range(4):
            commit(owner, VillageStep("right"))
        for op in ("enter", "engage", "pommel"):
            commit(owner, DungeonAction(op))
        old_rows = owner.snapshot().components
    old_bytes = path.read_bytes()
    with open_dungeon_world(*args) as owner:
        assert owner.working_path != path and path.read_bytes() == old_bytes
        assert owner.snapshot().components == old_rows and owner.snapshot().tick == 7
        commit(owner, DungeonAction("advance"))
        commit(owner, DungeonAction("equip:hammer"))
        room = next(row.state for row in owner.snapshot().components if isinstance(row, DungeonRecord))
        assert (room.weapon_id, room.pommel_used, room.combat.player_hp) == ("hammer", True, 5)


@pytest.mark.parametrize(
    ("trial", "weapon", "skill", "after_open", "after_skill", "first_player_turn", "hp_after"),
    [
        ("slime", "spear", "thrust", 3, 0, False, 4),
        ("guard", "hammer", "crush", 4, 2, True, 5),
    ],
)
def test_isolated_sparring_uses_the_same_loadout_and_opponent_rules(
    tmp_path: Path, trial: str, weapon: str, skill: str, after_open: int, after_skill: int,
    first_player_turn: bool, hp_after: int,
) -> None:
    seed = "3" * 64
    with pipe(tmp_path / "unused", seed=seed, trial=trial) as streams:
        fresh = object_value(send(streams, 1, "inspect")["dungeon"])
        assert fresh["inside"] is True and fresh["opponent_kind"] == trial
        setup = send(streams, 2, "dungeon", "equip:" + weapon)
        assert setup["tick"] == 1 and object_value(setup["dungeon"])["weapon_id"] == weapon
        start = object_value(send(streams, 3, "dungeon", "engage")["dungeon"])
        assert (start["orc_hp"], start["player_turn"]) == (after_open, first_player_turn)
        request = 4
        if not first_player_turn:
            send(streams, request, "dungeon", "advance")
            request += 1
        struck = object_value(send(streams, request, "dungeon", skill)["dungeon"])
        assert (struck["orc_hp"], struck["last_skill"], struck["skill_used"]) == (after_skill, skill, True)
        if after_skill:
            skipped = send(streams, request + 1, "dungeon", "advance")
            struck = object_value(skipped["dungeon"])
            assert struck["last_action"] == "stagger" and struck["player_turn"] is True
        assert struck["player_hp"] == hp_after
    with pipe(tmp_path / "unused", seed=seed, trial=trial) as streams:
        assert send(streams, 1, "inspect")["dungeon"] == struck
    assert not (tmp_path / "tmp/generated-village").exists()
    assert (tmp_path / "tmp/dungeon-trials/v1" / trial / seed / "game.sqlite").is_file()
