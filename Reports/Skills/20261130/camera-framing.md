# 横屏技能编辑取景调整

2026-11-30，Unity 2022.3.62f3c1。

主 Game 视图与 Scene 取景使用正交相机，俯角由约 38.9° 调为 18°，水平斜角 -25°。根据施法者和全部预览目标的实际网格范围计算中心与正交尺寸，保留技能边缘空间。整体取景为默认模式，近距取景进一步放大 15%。停止预览时先恢复单位，再计算取景，避免按死亡或击退后的姿势复位镜头。

预览读取现有 UnitAppearance 的 Model/Height 配置，使用实战同样的 8% 高度差阈值归一化体型。这样原始怪物网格的尺寸不会挤占施法者画面。没有对应配置的预制体保留原有导入比例。

独立 9∶16 窗口标注为编辑预览，按横屏相同可视宽度扩展竖向范围。整体取景/近距取景用于观察编辑效果，实战相机参数由 PortraitBattleCameraSettings 控制。

## 验证与证据

- 编译成功，最终 Console Error 为零。
- 近距离 1.3 米、默认远程距离 3.6 米、大体型 Giant 施法者均实际创建和采样。几何投影检查完整在画面内，并检查了原始 PNG。
- 当前 storm_pool 编辑草稿通过正常预览播放，录制以 contentAuto 结束。记录为 camera-playback.json。
- Game 视图为 960×540，主相机俯角为 18°。竖屏截图为 540×960，截图后恢复主相机 aspect=1.77777779。
- 原技能、角色预制体、场景和 ProjectSettings 文件本轮未改写。测试大体型施法者后已恢复 Storm/Storm，并保留现有未保存草稿。当前窗口留在近距取景、默认远程距离、0.45 秒供观察。

[远程取景](camera-ranged.png) · [近距离取景](camera-near.png) · [巨像取景](camera-giant.png) · [竖屏概览](camera-portrait.png)

## MCP 更新

capture 增加 view=Portrait|Game，默认 Portrait，旧调用继续输出 9∶16。Game 默认输出 960×540。status 增加 previewCameraMode=EditingLowAngleAutoFit。diagnostics 的 units 返回 scale 与 framing，含几何投影范围、角色占画面高度比例及 fullyInFrame，便于后续检查出框。

参数预览使用会话状态，角色和相机调整用于编辑观察。此轮仅 Unity Editor 验证。

技术依据为 [Unity 2022.3 BakeMesh API](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SkinnedMeshRenderer.BakeMesh.html)。缩放骨架的取景计算同时通过项目实际图像校核。
