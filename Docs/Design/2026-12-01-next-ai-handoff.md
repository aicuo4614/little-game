# 下一位AI交接摘要

日期：2026-12-01。项目 `E:/Project/little-game`。先读根目录AGENTS.md，最新决定优先。本文件为用户要求的暂停交接，不代表所有候选已经接入。

## 用户最新目标与本轮暂停指令

- 最终目标：已确定的角色能通过正常招募、部署、升星和战斗流程正常战斗。实图、隔离试样和技能预览只是中间步骤，不应继续无限盘素材而不接入。
- 用户询问“还没到技能编辑器这步吗”，当前优先级已转为先用赤蔷骑士现有普攻/盾锋做完整动作—出手—命中—收招闭环，再分批接入角色。无需等42席全部素材审完才开始技能工作。
- 用户最后要求额度不足，写摘要进项目，**所有东西提交并推送，然后先不干活**。本次不继续实现技能、不替用户确认设计。后续接手需根据新会话指令恢复。
- 当前分支dev，origin为git@github.com:aicuo4614/little-game.git。用户明确授权全部项目改动提交推送，覆盖AGENTS中“未经用户要求不提交”的默认限制。外部素材源只读、不付费、不自行手机构建。

## 已完成，优先看这些文档

1. `Docs/Design/2026-12-01-star-appearance-and-roster-review.md`：新包实图、步行/骑乘/进化与身份计数。
2. `Docs/Design/2026-12-01-local-roster-visual-review.md`：原28个本地候选的依赖/外形问题历史。
3. `Docs/Design/2026-12-01-roster-optimization-proposal.md`：推荐42席条件方案与新增替补。
4. `Docs/Design/2026-12-01-human-equipment-repair.md`：现有四名人类已补武器，进入正常战斗并通过前三波。
5. `Docs/Design/2026-12-01-zelda-candidate-repair.md`：H05～H09的隔离轴向、材质、武器与短段动作修复。

机器清单在`Reports/Design/20261201-unit-roster`：expanded-roster.json保留原43席、储备、旧条件方案和用户修改；roster-optimization-proposal.json另存42席提案。各角色有localReview、equipmentReview、candidateAssemblyReview等分阶段证据，旧图不当作最新现状。

## 角色池与确认边界

- 每族、每职至少6名不同身份；星级、颜色、坐骑、进化不重复计数。英雄怪物共用机制，怪物也能招募。
- 只有Knight称号“赤蔷骑士”明确确认，其余多为暂名。42席仍是条件提案，不能把用户要求角色进入战斗解释成所有称号/职业/技能/数值已定案。
- 推荐42席：原43席暂不纳入E05/S02/B03/O03/U08，加入H10/B07/U09/O07；人类10、亡灵8、精灵/海族/野兽/兽人各6；骑士7、战士10、射手6、法师7、刺客6、术士6。
- E04/E05步行/骑射建议同身份，未确认合并；H10已有TinyHero弓手补射手位。E01暗甲盾卫不是E02金甲步行/骑乘那组。
- B07蜘蛛王“织毒猎手”拟野兽/刺客；U09角冠骷髅“幽焰咒师”拟亡灵/术士；O07斧盾兽人“铁颚盾卫”拟兽人/骑士。O07轻重装只计一名，可选升星映射未定。
- S02橙黑三头蛇海族依据不足；B03蝙蝠源网格/Avatar/动作引用失效；O01/O03旧蓝肩甲兽人重复风险；U08持剑幽魂先留储备，不能硬说术士。
- 六种族方向：人类法力、亡灵概率复活一次、精灵闪避、海族魔抗、野兽攻击、兽人攻速（无残血条件）。六职业方向：骑士护甲、战士生命、射手距离、法师降敌方魔抗、术士回血、刺客待定。档位/范围/数值未定，不擅自全改配表；当前人口上限7。
- 每角色一个种族一个职业、普攻和三个随一二三星解锁的固定技能，主动100法力，每波0法力，优先技能三→二→一。具体新角色技能尚未完整设计。

## 已有角色正常战斗的真实进度

正常商店仍是原8名人类/亡灵英雄，**不是42席均已运行**。`Assets/LittleGame/Resources/BattleTables/units.csv`仍有旧四职业/两族基线，例如Knight运行显示名仍“骑士”、职业仍Warrior；本轮没有把新骑士/术士/六族设计写入运行规则。

现有Knight/Ranger/Mage/Rogue的原Prefab确实缺武器，已从授权KayKit原包补5件：Knight剑盾、Ranger弓、Mage杖、Rogue匕首，挂作者handslot.l/r并复用Roco。四个`Assets/Package_Unit/Low/Base`Prefab已实际修复，生成器同步，不是仅修照片。

弓使Ranger原始总包围盒增高约4.9%，已修运行身体归一化跳过Equipped_装备；四人实战身体高度仍1.18。相关实现：KayKitEquipment.cs、UnitAssetBuilder.cs、BattleUnitModelControl.cs、BattleUnit.cs；新资源导入工具import_kaykit_equipment.py，完整KayKit导入脚本也同步。

正常pointer购买、候补双击部署、前三波自然通过，游侠archer_basic有实际命中；最后第4波准备后退出Play。138份运行配表/绑点JSON/动画文件哈希未变；证据`Reports/Design/20261201-unit-equipment`。没有十波全程/手机/完整技能与星级验收。

## H05～H09最新修复边界

这五名源模型原本都是Generic/NoAvatar，动作630条绑定均能找到骨骼。旧预览外层GO与动作root重复−90°导致倒地；仅在`Assets/LittleGame/Art/ZeldaCandidateTrials`派生试样取消外层重复转换并派生Generic Avatar，未改源Importer、Rig、FBX或Clip。

补剑盾/单手斧/法杖，去掉武器FBX里的UCX/UBX碰撞壳显示，盾局部X90°校准。H08匹配Ally色板，其余PolyArt。H05/H09保留原深棕裸脸，另有FaceReadable暖棕材质选项；只分面部材质槽并偏移原色板取色，源贴图、顶点、UV、骨权重、bindpose、索引集合未改，不视为用户已选肤色。

五席15张推荐动作图，Walk/Attack分别0～0.6s每0.1s的Animator.Update检查，共70姿态/40帧。均站立、外层根稳定、各状态7不同姿态。**不是完整循环、脚滑、持续播放、完整技能或正常战斗验收，五人尚未加入商店。** 20项源资产及原138份文件哈希未变。编译和最终Console四类0，场景干净。`Reports/Design/20261201-zelda-candidates`有全部证据。

复现菜单：Probe Zelda Candidate Rigs、Build Zelda Candidate Trials、Validate Zelda Candidate Playback。脚本ZeldaCandidateReview.cs，报告脚本write_zelda_review.py。

## 当前正在转入技能编辑器：重要现场

技能编辑器工具已可用，无需Computer Use。刚执行unity_skill_editor_open，打开编辑器后，尝试加载shield_basic被正确拦截：**原storm_basic有未保存草稿**。没有丢弃，没有覆盖storm_basic源文件，没有改shield_basic/shield_skill。

已把当前MCP缓冲区完整读回备份到：

- `Reports/Skills/20261201-handoff/preserved-storm-basic-editor-buffer.json`：带revision、原路径和各Clip配置的读回记录。
- `Reports/Skills/20261201-handoff/preserved-storm-basic-draft.json`：从缓冲区重建的Timeline草稿，后续加载前应validate，不能当成已批准覆盖源文件。

草稿revision：FB855035524923D9D2008DCC3F8E607A45392985ADB3464551174AFC2FDB2995。源路径是Assets/Package_Unit/Timeline/Base/storm_basic.json，预览Mage/Mage。

下一位先查unity_skill_editor_status/read_timeline。需要切换时间轴时，用command load的discardChanges参数明确处理：只有确认备份完整后才丢弃当前缓冲，不把“加载失败”当工具断连。

命令契约由unity_skill_editor_catalog返回。常用：

- command load(arguments={path,discardChanges:true})；直接unity_skill_editor_load不接受discardChanges，会保护未保存文档。
- preview_unit(revision,address)、animations(clipKey)、preview_stage(mode=Battle|Detail,distance)、diagnostics、capture(view=Portrait|Game,width)、validate。
- edit支持patch_timeline、patch_clip、patch_event等，需读revision；save/revision后才写源。
- 打开临时横屏960×540；close命令恢复原540×960。另有固定9:16监视窗，细节机位与实战比例分开验收。

### 已查到的具体技能问题，优先做这个

`Assets/Package_Unit/Timeline/Base/shield_basic.json`和`shield_skill.json`的PreviewCasterAddress、Type2动画PrefabPath仍是**Shield/Shield（旧TinyHero）**，而正常角色已经是**Knight/Knight（KayKit，现有剑盾齐全）**。预览和实际角色不一致，应该先修正再校准时序。

当前两条Timeline均ParamName=Attack、AnimatorStateSpeed=1.5；普攻hit事件0.12s、盾锋0.13s。命中特效、定帧等通过PreKey连线跟随事件，不能只改StartTime留下事件连接不一致。DurationBindClipKey分别为shield_basic_hit/shield_skill_hit。

应先用实际Knight_Attack及KayKit源动作采样/动画列表查看剑盾运动，再决定是否调整hit帧和视觉动作，不直接沿用旧Shield的0.12/0.13秒，也不要为“盾锋”凭空认定一个新技能方案。此前盾击/坚韧等名字只是当前运行基线，不是新设计已确认。

现有技能资源只以Package_Unit/Timeline/Base为技能源，不新增Resources镜像。技能编辑器和实战共用TimelinePlayback；改时序后需同步规则导出、实际命中/表现排程与MCP检查，再正常购买Knight实战回归。可参考`Reports/Skills/20261130/projectiles/README.md`和verify_projectile_calibration.py/verify_projectile_combat.py的验证方式，不能直接运行旧脚本误覆盖当前试玩状态或素材。

## 仍需继续的素材工作（未取消，优先级在技能闭环之后）

- O02源Berserker.prefab只有剑Renderer，已找回身体FBX与orc_mat，但尚未装回完整武器。
- U05旧ModelNew/BoneGuard是AnimatedMesh静态烘焙网格；原授权Characters/003_Undead_BoneGuard有skeleton_swordsman_animated.fbx、003_Undead_BoneGuard_1/2、DropShield、controllers和anim，应先检查原骨骼动作能否复用，不直接另买或把静态图当通过。
- 上一轮刚读了这两个源目录和脚本，**还没有为O02/U05做新修改**。
- H05～H09需要完整动作/死亡/转向/循环与固定实战竖屏机位、标准绑点。之后整理推荐/储备/待修复清单并按每族每职至少6名重算，逐批走正常商店、战斗和升星。

## 工具与安全边界

Unity2022.3.62f3c1、URP14.0.12、MobilePipeline、3D Linear、角色Roco/Character及既有描边；Cutout实现和17项GPU证据已有。HUD Overlay/Gamma保持。

Unity MCP端口3833，先核对unity_get_project_info.dataPath=E:/Project/little-game/Assets，可能同时开Demo工程。编译/导入暂时断连时看Editor.log，不盲目重跑。缺工具可参考Tools/Preparation/smoke_mcp.py的HTTP初始化，不跑旧Preparation主测试。

四包完整原档在E:/Art/plugins，已按需提取，不是整包全部导入；已核对原档存在。外部AutoClash、PELibDemo、Demo与素材收藏室只读。来源登记Docs/Art-Resource-Catalog.md。

截至最后已完成的修复检查：Unity停止Play、Combat场景干净；随后只打开了技能编辑器并读未保存草稿，尚未开始技能修改。未构建手机。交接提交不意味着所有角色/技能工作已完成。
