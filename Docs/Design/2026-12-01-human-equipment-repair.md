# 既有人类角色：原配武器装配修复

日期：2026-12-01。本轮修复已有角色的实际表现；不确认42席提案、不新增角色身份、职业、技能或数值。

## 修复结果

![骑士、游侠、法师和无帽盗贼装配后](../../Reports/Design/20261201-unit-equipment/humans-equipped.png)

左起为Knight（已确认展示名赤蔷骑士）、Ranger、Mage、Rogue。其他称号仍待设计；运行配表的旧名称及职业基线本轮未改。图由本项目Unity、Roco、MobilePipeline/URP14/Linear及既有描边隔离拍摄，不是手机图。

源码和Prefab核查确认：四人的武器原先既没有保存在Prefab里，也没有运行时另行挂载，不能归因于预览相机漏拍。已有授权KayKit免费包包含配套武器和原生handslot，采用原配装配修复：

| 既有角色 | 右手handslot.r | 左手handslot.l |
| --- | --- | --- |
| Knight | 单手剑sword_1handed | 红白盾shield_badge_color |
| Ranger | 保留原动作手势 | 带弦弓bow_withString |
| Mage | staff | 保留原动作手势 |
| Rogue | dagger | 保留原动作手势 |

装备在作者原生手持插槽下使用位置/旋转零偏移、比例1，不使用Root、Head或投射点冒充手部插槽。材质复用各角色现有Roco材质与贴图，未另换光照方案。新增名以Equipped_为前缀，重复执行不会叠加；不修改已有Node_绑点。

直接修改四个既有Assets/Package_Unit/Low/Base角色Prefab，未重建角色，也未修改Rig、动作Clip、AnimatorController、绑点JSON或UnitAppearance高度。UnitAssetBuilder同步调用同一装配逻辑，避免以后生成角色又丢失装备。

## 装备不能改变身体比例

Ranger带弓后的原始整体包围盒由约2.452586升至2.573355，增加4.924%。原运行归一化按全体Renderer计算高度，会因弓长而把身体缩小。现改为身体归一化跳过Equipped_后代Renderer；装备继续参与正常渲染和显示控制。未改碰撞、导航半径、射程或属性。

四名角色经实际资源包加载、对象池与正常部署后，MCP测得：

| 角色 | 原始归一身体高度 | 最终模型倍率 | 身体世界高度 | 跳过装备Renderer |
| --- | --- | --- | --- | --- |
| Knight | 2.72067475 | 0.4337159 | 1.18 | 2 |
| Ranger | 2.45258617 | 0.481124759 | 1.18 | 1 |
| Mage | 2.8323307 | 0.416618 | 1.18 | 1 |
| Rogue | 2.35798836 | 0.500426531 | 1.18 | 1 |

以上是本轮Editor对象的测量，不是手机性能或规则体型调整。生成器的绑点初始高度计算也跳过新装备，防止武器长度影响后续角色重建。

## 实际验证

- 四人各有装配前/后Idle、Walk、Attack截图，共24张，见Reports/Design/20261201-unit-equipment；独立截图自动取景，不能拿图中占屏大小推断实战模型缩放。before.prefab.txt留存修复前文本。
- 正常1金币空军团启动，经玩家共用pointer购买Knight并自动上场，第一波自然完成；过波金币用于正常刷新、购买Rogue/Mage/Ranger，通过候补双击部署，第三波四人均在场。
- 三波自然完成，进入第4波准备；记录到Ranger的archer_basic开始、发射与命中事件（末段记录命中28），不是调试直接结算。
- 四人装备均能通过get_view观察，插槽offset=0、启用且Shader受支持；身体世界高度均约1.18。正常首波截图与四人现场见下图及机器记录。
- 编译成功，最终Console Error/Exception/Assert/Warning均0；退出Play，Combat场景未脏。138份配表、绑点JSON、动画文件内容哈希未变。共享Roco此前ShaderUtil潜在未初始化警告仍保留，Console零警告不等于Shader编译器零警告。

![正常首波实际GameView](../../Reports/Design/20261201-unit-equipment/normal-first-wave.png)

![四人实际GameView](../../Reports/Design/20261201-unit-equipment/normal-four-heroes.png)

## MCP与复现

little-game.combat增量版本3.4.1，状态schema9兼容。get_view的presentation.actors新增equipment（名称、父插槽、启用、局部偏移）、normalizationBodyHeight、normalizationEquipmentSkipped及modelScale。未新增操作，静态工具源码说明同步；无需重启MCP服务即可使用扩展诊断。

资源提取：python -X utf8 Tools/Preparation/import_kaykit_equipment.py，或完整KayKit准备脚本。菜单Little Game/Characters/Equip Existing KayKit Humans只对四个现有Prefab补装备并生成前后图，不调用全量角色重建或强制Rig转换；重复执行不叠加装备。Inspect Live KayKit Equipment只读记录当前活跃角色的装备。

## 未完成项

这次证明四人的装备已进入既有正常玩法，不等于全部技能Timeline、逐星级绑点、箭矢搭弦/拉弦细节和精准武器接触帧已逐项验收。Ranger的弓已可见，原“该Prefab没有弓”的现状由本报告覆盖；旧图保留为历史证据。

H05～H09的临时材质和动作轴向、H05/H06独立骑士完整装配、O02武器、U05动画以及新候选的技能仍未完成。原43席、42席条件方案与身份取舍没有自动确认。没有手机构建/安装、没有十波全程验收、没有提交推送。
