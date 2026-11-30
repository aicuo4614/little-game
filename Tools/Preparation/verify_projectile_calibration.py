"""三种基准弹体的实际 Unity 预览回归，保留尺寸、出手点和截图证据。"""
import json
import math
import shutil
from capture_skill_review import ROOT, connect, call, command

OUT = ROOT / "Reports/Skills/20261130/projectiles"


def main():
    connect()
    OUT.mkdir(parents=True, exist_ok=True)
    rows = []
    for skill in ("archer_basic", "storm_basic", "frost_basic"):
        for team in ("TeamA", "TeamB"):
            for distance in (1.3, 3.6):
                command("load", path=skill, discardChanges=True)
                call("unity_skill_editor_set_preview", casterTeam=team, quality="Low")
                command("preview_stage", mode="Detail", distance=distance)
                call("unity_skill_editor_seek", time=.001)
                doc = call("unity_skill_editor_read_timeline")
                clip = next(c for c in doc["clips"] if c["type"] == "PlayBullet")
                launch = clip["contentStart"]
                call("unity_skill_editor_seek", time=launch + .001)
                start = command("diagnostics")
                bullet = start["projectiles"][0]
                error = math.dist(bullet["launchPosition"], bullet["currentSourcePoint"])
                assert error < .025, (skill, team, error)
                assert bullet["independentWorldScale"]
                assert all(abs(s - 1.8) < .0001 for s in bullet["rootWorldScale"]), bullet
                call("unity_skill_editor_seek", time=launch + bullet["flightDuration"] * .48)
                capture = command("capture", view="Game")
                assert any(p["active"] for p in capture["state"]["projectiles"]), capture
                name = f"{skill}-{team}-{distance:g}"
                shutil.copy2(capture["path"], OUT / (name + ".png"))
                validation = command("validate")
                assert validation["editor"]["valid"] and validation["battle"]["valid"], validation
                rows.append({"skill": skill, "team": team, "distance": distance, "launch": launch,
                             "socketErrorMetres": error, "capture": name + ".png", "state": capture["state"]})
                call("unity_skill_editor_stop")
                assert not command("diagnostics")["projectiles"]
                print(name, "passed", flush=True)
        # 保存派生时长和连线时间；这三份本轮配置已明确修改。
        command("load", path=skill, discardChanges=True)
        call("unity_skill_editor_seek", time=.001)
        doc = call("unity_skill_editor_read_timeline")
        command("save", revision=doc["revision"], overwrite=True)
    (OUT / "preview-validation.json").write_text(json.dumps({"passed": True, "cases": rows},
        ensure_ascii=False, indent=2), encoding="utf-8")
    print("PROJECTILE_PREVIEW_PASS", len(rows), flush=True)


if __name__ == "__main__":
    main()
