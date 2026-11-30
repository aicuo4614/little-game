# 全角色绑点校准

2026-11-30。本次覆盖 UnitPackage/Low/Base 全部 17 个角色，包含八名首批英雄、五种怪物、四个早期角色。每名保留七类标准绑点，共 119 个绑定。

## 看图

- [八名英雄总览](All-heroes.png)
- [五种怪物总览](All-monsters.png)
- [四个早期角色总览](All-legacy.png)

四视角图依次展示待机正面、攻击正面、攻击侧面和行走斜面。原始渲染、节点投影 JSON 和标注图均使用 All- 前缀保存，上一轮四角色证据保留。

黄色为头部，绿色为身体中心，橙色为脊柱，青色为左手语义点，红色为右手语义点，紫色为 Custom1 攻击或施法发射点，白色为地面根点。左右按角色自身定义。疾行狼左右手语义对应前爪，寄居蟹对应双钳，巨像对应双拳。二维标记根据 Unity 相机投影生成，模型内部点也会标出。

## 角色与发射点

| 角色 | 复核图 | Custom1 父骨骼或武器 |
| --- | --- | --- |
| Archer | [四视角](All-Archer-review.png) | BowJoint01 |
| Armored | [四视角](All-Armored-review.png) | RigRArmPalm |
| Frost | [四视角](All-Frost-review.png) | Wand06 |
| Giant | [四视角](All-Giant-review.png) | Hand_R |
| Grunt | [四视角](All-Grunt-review.png) | RigRArmPalm |
| Healer | [四视角](All-Healer-review.png) | RigRArmPalm |
| Knight | [四视角](All-Knight-review.png) | handslot.r |
| Mage | [四视角](All-Mage-review.png) | handslot.r |
| Ranger | [四视角](All-Ranger-review.png) | handslot.l |
| Rogue | [四视角](All-Rogue-review.png) | handslot.r |
| Runner | [四视角](All-Runner-review.png) | RigJaw |
| Shield | [四视角](All-Shield-review.png) | OHS12_Sword |
| Skeleton_Mage | [四视角](All-Skeleton_Mage-review.png) | handslot.r |
| Skeleton_Minion | [四视角](All-Skeleton_Minion-review.png) | EquippedCrossbow |
| Skeleton_Rogue | [四视角](All-Skeleton_Rogue-review.png) | handslot.r |
| Skeleton_Warrior | [四视角](All-Skeleton_Warrior-review.png) | handslot.r |
| Storm | [四视角](All-Storm-review.png) | Wand02 |

四足狼的发射点位于嘴前并跟随下颌。狼人跟随右爪，寄居蟹跟随右钳，巨像跟随右拳，向日葵妖精跟随右手。身体中心与脊柱使用各模型的实际骨架，头部避开 Gizmo 和辅助控制节点。飞行妖精的 Root 位于地面，身体与头部跟随悬浮动作。

Archer 使用弓的握持骨骼，Shield 使用剑刃前段，Storm 与 Frost 使用法杖顶端。KayKit 当前缺武器的英雄按手部发射设点，骷髅弩手按现有弩模型前端设点。既有武器缺失、骷髅弩横向持握以及全部技能精确释放时序仍按上一轮报告保留，当前点位对应现有模型。

## 验证结果

- 编译成功。全部 17 个预制体通过 MCP 打开、编辑、保存并重新读取。
- [全角色恢复检查](all-validation.json)逐个删除隔离副本的 Node_ 节点，再从实际 JSON 重建。七类引用、路径、局部位置、旋转和缩放均恢复一致，技能预览 JSON 兼容检查通过。
- [动画检查](all-animation-validation.json)覆盖每名角色的待机、行走、攻击早段、攻击后段正面与侧面、受击、死亡，巨像额外检查 Slam，共 120 次采样。局部挂接坐标无漂移，头部和发射点随动作移动，全部节点投影位于画面内。采样前后编辑版本相同。
- [正常玩法检查](all-combat-validation.json)使用种子 173，通过正常招募、部署、奖励与开战指令完成十波，最终 Won。五种怪物全部在正常配置中出场，我方实际招募覆盖 Knight、Skeleton_Minion、Mage、Rogue、Skeleton_Warrior。其余角色完成隔离动作和数据恢复验证。
- 最终 Console Error 为零，已退出 Play。验证平台为 Unity Editor，本次未构建手机包。

## MCP 与使用

扩展 little-game.character-editor 更新至 1.1.0。现有 catalog、open、read、edit、save、undo、capture 沿用共用操作逻辑。edit 的 move 新增 positionSpace，可选 parent 或 character，默认 parent。只有 position 受此字段影响，euler 始终表示父级局部旋转。该能力用于非人形骨架的精确位置校准。

截图取景现在使用当前姿势烘焙网格的实际边界。验证菜单为 Little Game/Combat/Verify All Character Bindings。

通过角色窗口内「保存角色与绑点」更新预制体及同目录恢复 JSON。角色资源生成器会恢复这些手工点位，父骨骼变更或缺失时会明确报错。
