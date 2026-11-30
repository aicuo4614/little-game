# 技能编辑器临时横屏 Game 视图

2026-11-30，Unity 2022.3.62f3c1，E:/Project/little-game。

打开技能编辑器时保存 Game 视图原尺寸选项，再切为 960×540 横屏。主预览相机使用 16∶9。关闭窗口时恢复原尺寸、比例和选项，本工程验收基线为 540×960 竖屏。独立技能竖屏监视窗及其截图仍按 9∶16 渲染，渲染结束后恢复主相机的横屏投影。

恢复记录使用 SessionState，重复打开不会覆盖原记录，脚本重载期间保留记录。恢复发生于窗口真正销毁，脚本重载的 OnDisable 不触发恢复。

## MCP

- unity_skill_editor_status 新增 gameView，包含当前尺寸及暂存的恢复目标，窗口关闭后同样可查询。
- unity_skill_editor_command 的 game_view 查询尺寸状态。
- close 关闭窗口并恢复 Game 视图。未保存技能会拒绝普通关闭，keepDraft=true 沿用完整草稿恢复通道保留本 Editor 会话草稿，下次打开恢复文档、选择与 Undo 历史。
- diagnostics 的 aspect 表示主相机实际比例，portraitMonitorAspect 表示竖屏监视窗比例。

## 已验收

- 初始 Game 视图 540×960，打开后 960×540，记录的恢复目标为原 540×960 选项。
- 重复打开仍保留原恢复目标。
- MCP close(keepDraft=true) 实际关闭窗口，Game 视图恢复 540×960，并回到 Combat 场景。
- 再次打开恢复 storm_pool 草稿，全部 Clip 配置及选中项与关闭前相同，未保存状态保留。原技能 JSON 未改写。
- 主相机实际 aspect=1.77777779，竖屏监视窗比例 0.5625。
- Unity 编译通过，Console Error 为零。脚本重载后保持横屏及原竖屏恢复记录，再次实际关闭成功恢复 540×960，重开草稿保持一致。最终窗口保持打开供查看横屏。

验证范围为 Unity Editor 的窗口、视图和草稿状态。
