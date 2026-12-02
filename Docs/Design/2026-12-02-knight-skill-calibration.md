# 赤蔷骑士普攻与盾锋：技能编辑器到正常战斗

本轮推进已接入的 Knight，保持现有技能效果与数值。候选42席、职业归属和其他称号仍待审；没有把素材试样批量加入商店。

## 本轮修改

旧 shield_basic / shield_skill 预览指向 TinyHero 的 Shield/Shield，但实际 Knight 已是 KayKit。实际挥剑动作比旧预览长，盾锋之前也共用挥剑。现在新增骑士专用 knight_basic / knight_shield_strike，预览与运行均指向 Knight/Knight；盾锋使用项目已有 Melee_Block_Attack 的派生非循环动作 Knight_ShieldStrike。生成器保留这个状态。

| 项目 | 普攻 | 盾锋 |
|---|---:|---:|
| 动作 | Attack，横斩 | ShieldStrike，盾击 |
| 播放速度 | 1.5 | 1.5 |
| 命中点（开动作后的实际秒数） | 0.18 | 0.30 |
| 命中停顿 | 0.035 | 0.050 |
| 完整收招（含停顿） | 0.946111 | 0.761111 |

命中事件同时驱动原有出手特效、受击特效、停顿及盾锋震屏。命中点根据实际剑盾动作和逐帧武器轨迹校准，作为本轮实施参数，可以继续在技能编辑器调整，不等于用户确认了全部角色的技能设计。未改伤害、冷却、护甲、攻速、射程和导航半径。

Knight 的 basicTiming 与 ShieldStrike 的 timing 改为专用 Knight 绑定。共享 Shield 两条原文件保持逐字节不变，Skeleton_Warrior / BoneStrike / BoneGuard 保持旧绑定。Knight 三星的 Rally 仍走旧 Shield，未在本轮验收。

另修共享播放器两处停顿问题：总时长使用映射到全局后的动画终点；Animator 已在 TimelinePlayer 扣除停顿，SampleAnimation 不再重复扣一次。新时间轴以动作结尾绑定总时长，避免旧的受击片段结尾截断收招。

## 实际模型图

下图来自本项目 Unity 技能编辑器；不是概念图。沿用原有特效，本轮没有完成特效美术精修或逐像素可见性验收。

![挥剑命中姿态](../../Reports/Skills/20261202-knight/knight_basic-0.18.png)

![盾锋命中姿态](../../Reports/Skills/20261202-knight/knight_shield_strike-0.30.png)

![正常第一波盾锋](../../Reports/Skills/20261202-knight/knight_shield_strike-combat.png)

## 验证与复现

- 技能编辑器两条时间轴的资源和配置检查通过，TeamA / TeamB 各有竖屏采样。编辑器检查本身不代替运行验证。
- `Little Game/Skills/Validate Knight Skill Playback`：真实 Knight 的两套动作，在命中前、停顿中、收招中和结尾前各采样一次，共8次；共享运行播放器与直接采样参考姿态一致，最大记录误差0。两条完整播放时长正确。
- `Kabu/Tests/Skill Editor Compatibility`：新增有/无总时长绑定的停顿收招回归，确保最后一次动画采样抵达原动作结尾。
- Play 中执行 `python -X utf8 Tools/Preparation/verify_knight_skills.py`：seed173、空场1金币、玩家共用 pointer 买首名骑士并自动上场、后续正常购买/部署、前三波自然通过，到第4波准备。没有调试生成单位、注入法力或改属性。盾锋自然满法力释放，两类命中均有真实扣血事件；10次骑士攻击/施法样本，命中排程最大差0.000000510秒，收招最大差0.000000800秒。这里比较的是规则与表现排程，不是手机显示延迟；规则事件仍按固定步长结算。
- `dotnet run --project Tools/CombatTests/CombatTests.csproj` 与 `-- --skill-points` 通过；纯规则测试使用导航桩，不作为Unity或手机性能/平衡结论。
- 最终运行 Console 的 Error / Exception / Assert / Warning 均0。开发验证探针曾因缺省类型和缺少回收回调失败，探针补齐后重跑通过；不把此前失败记成通过。Shader编译器的既有警告不在此Console结论内。
- 退出 Play，Combat 场景未脏；关闭技能编辑器后 GameView 恢复540×960。未构建手机。

证据目录：`Reports/Skills/20261202-knight`。主要看 `combat-validation.json`、`runtime-pose-validation.json`、`editor-final-validation.json`、`scope-validation.json` 和 `final-console.json`。`combat-wave1.json` 是重复停顿修复前的初测，最终结论以 `combat-validation.json` 为准。原 storm_basic 草稿备份继续保留在12月1日交接目录，原源文件未改。

## 后续顺序

1. 验收骑士二/三星的被动与 Rally 表现、升星后的绑点和时序；Rally 的现有机制不是重新确认的最终技能方案。
2. 依次把既有 Ranger / Mage / Rogue 的真实模型、动作、弹体挂点、命中和收招闭环校准。
3. 解决 O02 / U05 等可用性问题后，按已确认身份分批接入新角色，每批检查正常招募、部署、升星和战斗。角色池提案及待定羁绊继续单独讨论。
