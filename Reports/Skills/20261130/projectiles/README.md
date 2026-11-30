# 三个基准弹体校准（2026-11-30）

## 本轮完成

普通箭 archer_basic、雷弹 storm_basic、冰弹 frost_basic。预览角色改为当前 Ranger、Mage、Skeleton_Mage；实战仍使用实际施法者。对应特效地址沿用 fx_arrow_basic、fx_lightning_orb、fx_ice_shard。

- 三个样本统一根世界倍率 1.8，UseOriginalScale=true，避免乘角色骨骼缩放。不是固定屏幕像素大小，实战镜头与编辑放大镜头仍自然呈现不同大小。
- 箭头、带折线尾迹的雷球、冰晶使用本工程生成的网格粒子，明确区分轮廓与颜色；原导入视觉保留但禁用。不新增 Prefab 业务脚本，仍共用 TimelineEffectPlayback 采样与 Demo 对象池。
- 使用当前攻击动作采样调整发射事件：普通箭 0.100s，雷/冰 0.180s。采样中箭手早段抬手、法师约 0.15~0.25s 前伸，后段回收，因此没有简单统一延后出手。起点使用 Custom1，终点使用 BodyCenter。
- 规则导出新增实际角色的出手与目标点映射，并按 UnitAppearance.Height 和现有 8% 阈值归一化；映射在一次导出中缓存。规则仍使用静态点估算飞行时长，表现从实际动画挂点出发，使用规则排定的到达时刻。这保证到达排程一致，不把静态估算写成逐帧骨骼距离精确解。
- 编辑器 Inspector 明确区分独立世界缩放与继承挂点倍率，显示实际根倍率、渲染包围盒和 960×540 投影包围盒。包围盒是保守范围，含粒子拖尾，不等于发光核心。
- MCP 编辑器 diagnostics/capture 与实战 get_view 同步提供弹体源/终点、实际倍率和尺寸。战斗扩展 2.4.1，状态 schema 8 兼容。

## 实际验收

- 基础规则点位验证：`dotnet run --project Tools/CombatTests -- --skill-points`，覆盖同一时间轴不同角色源点、旋转、升星倍率、兼容回退、非法坐标拒绝。
- 预览 12 组：三样本 × TeamA/TeamB × 1.3m/3.6m；根世界倍率恒定、首帧发射点贴合、资源和编排有效、停止后清理。详见 preview-validation.json。
- 正常玩法种子 173 完整十波 Won；种子 174 第一波补测 Skeleton_Mage。共 212 个远程技能实例，规则与表现命中排程最大差 0.000001000s（约 0.001ms，浮点排程比较，不是渲染延迟、帧率或手机性能）。详见 combat-validation.json。
- 三种基准弹体均通过正常招募、部署和开战出场，没有调试生成。实战截图见 combat-three.png 与各 *-combat.png。
- 战斗检查 Console Error/Exception 为零，已退出 Play；最终诊断字段修正后另做编译与一次预览读回。

## 保留边界

本轮逐项调校仅覆盖三个普攻样本。另八个弹道模板仍保留各自旧尺寸与发射时序，需要后续逐项校准；共享 fx_lightning_orb / fx_ice_shard 的技能会看到新的轮廓，不能据此认定其尺寸已验收。近战、范围和受击特效也没有写作全部完成。

Ranger、Mage、Skeleton_Mage 缺武器和骷髅弩横向持握的问题仍按角色绑点报告保留，当前从实际手部/现有弩挂点发射，没有声称武器握持已修复。

先前 storm_pool 未保存草稿已备份到 ../storm_pool-preserved-draft.json，原技能源文件未在本轮保存。所有结果来自 Unity Editor，未构建或安装手机包。

## 复查入口

- Little Game/Combat/Rebuild Readable Projectiles：重建三个弹体资源；Build Skill Effects 同样调用该策略。
- `python -X utf8 Tools/Preparation/verify_projectile_calibration.py`
- `python -X utf8 Tools/Preparation/verify_projectile_combat.py`（从正常重开开始，改变当前试玩局面）

## 最终状态

最近编译成功，Console Error/Exception 为零；有两条既存 BattleControlBase CS0114 编译警告，本轮未修改该文件。最终诊断见 final-diagnostics.json，visualLocalScale/visualWorldScale 读取实际启用视觉节点（历史采样最初版本读取首个子节点，对应禁用的原视觉，最终已修正）。

已退出 Play，技能编辑器停在 storm_basic 的 0.260s，选中弹道，方便直接查看本轮雷球。先前 storm_pool 原源文件未覆盖，草稿备份保留。
