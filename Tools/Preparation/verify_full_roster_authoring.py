"""完整角色制作入口验收；不保存或丢弃技能草稿，不注册运行角色。"""
import json
import sys
from pathlib import Path

import capture_skill_review as mcp

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Reports/Skills/20261202-all-roster"


def main():
    mcp.connect()
    mcp.call("unity_skill_editor_open")
    initial = mcp.call("unity_skill_editor_status")
    if initial.get("hasUnsavedChanges"):
        raise RuntimeError("当前存在未保存草稿，保留原样并停止切换验收")
    manifest = json.loads((OUT / "manifest.json").read_text(encoding="utf-8"))
    results = []
    try:
        for role in manifest:
            for skill in role["skills"]:
                if skill.get("passive"):
                    results.append({"id": role["id"], "slot": skill["slot"], "passive": True,
                                    "tableExists": (ROOT / "Assets/LittleGame/Resources/BattleTables/skills.csv").is_file()})
                    continue
                loaded = mcp.call("unity_skill_editor_load", pathOrTimelineId=skill["timelineId"])
                state = mcp.call("unity_skill_editor_status")
                if state.get("hasUnsavedChanges"):
                    raise RuntimeError("加载后出现未保存状态，停止后续切换")
                if state.get("effectiveCasterAddress") != role["address"]:
                    raise RuntimeError((role["id"], state))
                results.append({"id": role["id"], "slot": skill["slot"], "loaded": loaded,
                                "effectiveCasterAddress": state["effectiveCasterAddress"],
                                "previewValidated": mcp.command("validate")})
            (OUT / "editor-entry-validation.json").write_text(json.dumps(results, ensure_ascii=False, indent=2), encoding="utf-8")
            print(role["id"], "slots", len(results), flush=True)
        # 修改仅发生在验收缓冲区，验证保护后用 Undo 恢复；绝不保存测试描述。
        before = mcp.call("unity_skill_editor_read_timeline")
        mcp.call("unity_skill_editor_edit", revision=before["revision"], dryRun=False,
                 operations=[{"action": "patch_timeline", "patch": {"Description": "temporary authoring guard verification"}}])
        try:
            mcp.call("unity_skill_editor_load", pathOrTimelineId="knight_shield_strike")
            raise AssertionError("未保存草稿没有阻止切换")
        except RuntimeError as error:
            blocked = str(error)
        after = mcp.call("unity_skill_editor_read_timeline")
        mcp.command("undo", revision=after["revision"])
        restored = mcp.call("unity_skill_editor_read_timeline")
        def content(doc):
            return {k: v for k, v in doc.items() if k != "revision"}
        guard = {"blocked": blocked, "sameTimelineAfterBlockedLoad": after.get("timelineId") == before.get("timelineId"),
                 "undoRestoresDocument": content(before) == content(restored)}
        (OUT / "unsaved-guard.json").write_text(json.dumps(guard, ensure_ascii=False, indent=2), encoding="utf-8")
        assert guard["undoRestoresDocument"], guard
    finally:
        state = mcp.call("unity_skill_editor_status")
        if not state.get("hasUnsavedChanges") and initial.get("timelineId"):
            mcp.call("unity_skill_editor_load", pathOrTimelineId=initial["timelineId"])


if __name__ == "__main__":
    main()
