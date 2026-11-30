"""正常招募/部署/开战，核对规则与表现命中排程并采集三种实战弹体。"""
import json
import shutil
import time
from pathlib import Path
import verify_combat as combat

OUT = combat.ROOT / "Reports/Skills/20261130/projectiles"


def main():
    combat.mobile.connect_editor()
    OUT.mkdir(parents=True, exist_ok=True)
    combat.OUT = OUT
    rows, waves, captures = {}, [], {}
    max_error = 0
    for seed, count in ((173, 10), (174, 1)):
        combat.action("restart", seed=seed)
        combat.action("set_speed", speed=1)
        for wave in range(1, count + 1):
            state = combat.state()
            assert state["phase"] == "Preparation", state
            for _ in range(state["spins"]):
                combat.arrange()
                if combat.state()["pending"]:
                    break
                combat.action("spin")
                combat.wait_recruit_anim()
            combat.arrange()
            setup = combat.state()
            assert setup["deployedCount"] > 0
            combat.action("start_wave")
            deadline = time.monotonic() + 120
            while True:
                state = combat.state()
                view = combat.call("get_view")
                skills = {s["id"]: s for s in state["skills"]}
                for visual in view["presentation"]["skillTimeline"].get("active", []):
                    skill = skills.get(visual["skillInstanceId"])
                    if not skill or skill.get("projectileSpeed", 0) <= 0:
                        continue
                    if visual["visualImpactAt"] is None:
                        continue
                    error = abs(skill["impactAt"] - skill["startedAt"] - visual["visualImpactAt"])
                    max_error = max(max_error, error)
                    key = f'{seed}:{wave}:{skill["id"]}'
                    rows[key] = {"seed": seed, "wave": wave, "rule": skill, "visual": visual,
                                 "differenceSeconds": error}
                    ident = skill["timelineId"]
                    if ident in ("archer_basic", "storm_basic", "frost_basic") and ident not in captures and visual.get("projectiles"):
                        combat.action("pause", paused=True)
                        frozen = combat.call("get_view")
                        shot = combat.call("capture_view")
                        path = OUT / (ident + "-combat.png")
                        shutil.copy2(shot["path"], path)
                        captures[ident] = {"path": path.name, "state": combat.state(), "view": frozen}
                        combat.action("pause", paused=False)
                if state["phase"] != "Fighting":
                    break
                assert time.monotonic() < deadline
                time.sleep(.06)
            assert state["phase"] != "Lost", state
            waves.append({"seed": seed, "wave": wave, "phase": state["phase"],
                          "heroes": sorted({u["heroId"] for u in state["units"]})})
            print(seed, wave, state["phase"], "samples", len(rows), "max error", round(max_error, 6), flush=True)
            if state["phase"] == "Reward":
                combat.action("choose_reward", reward="Reinforcements" if "Reinforcements" not in state["rewards"] else "WideStorm")
            if wave < count:
                combat.action("next_wave")
        if count == 10:
            assert combat.state()["phase"] == "Won"
    assert len(rows) > 20 and max_error < .001, (len(rows), max_error)
    assert set(captures) == {"archer_basic", "storm_basic", "frost_basic"}, list(captures)
    result = {"passed": True, "platform": "Unity Editor", "debugSpawns": False,
              "maxDifferenceSeconds": max_error, "samples": list(rows.values()), "waves": waves,
              "captures": captures}
    (OUT / "combat-validation.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
    print("PROJECTILE_COMBAT_PASS", len(rows), max_error, flush=True)


if __name__ == "__main__":
    main()
