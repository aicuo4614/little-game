# 2026-12-02 角色技能制作交接

用户因额度不足要求停止开发、写摘要换AI继续。本次只保存交接；最后这批完整角色池改动**尚未提交/推送**。不要清理、reset或覆盖当前工作区。

## 用户最新目标

用户不接受一直停留在“首批8名”。需要整个角色池都准备到可人工逐个编辑技能，最终能正常招募、部署、升星、战斗。角色阶段完成后，还希望把之前参考的特效资源集中拿进来，但**特效资源库必须放在打包目录之外**，选中使用的依赖再进运行包。源素材只读、不自行采购、不构建手机。

目前以原资料中的 `visual_review_optimized_42` 作为完整制作清单，候选名称/种族职业/合并及技能数值仍不自动变成已确认决定。每名角色一个种族、一个职业、普攻及三个固定技能；主动被动可混合。具体已有规则以AGENTS最新条目优先。

## 已提交的基线

当前分支dev，origin为 `git@github.com:aicuo4614/little-game.git`。

- `d35370fe`：赤蔷骑士普攻/盾锋校准，实际Knight模型、独立时间轴；修HitStop重复扣时和播放器总时长映射。正常前三波通过。
- `bf8e8300`：8名现有英雄的技能生产台与独立绑定，已经推送origin/dev。24条普攻/主动时间轴、8被动配表入口，正常seed173十波Won，288次实例路由匹配，覆盖7名英雄14种绑定。持弩骷髅/三星主动未覆盖，不是所有技能实战通过。

基线资料：`Docs/Design/2026-12-02-knight-skill-calibration.md`、`2026-12-02-skill-production-workbench.md`；证据分别在Reports/Skills/20261202-knight和20261202-production。

## 本次完整42席工作：未提交

用户质问“怎么还是首批”后，范围扩大到完整42席。

最新清单：`Reports/Skills/20261202-all-roster/input.json`，由expanded-roster.json的42席条件方案展开。排除E05/S02/B03/O03/U08，加入H10/B07/U09/O07；原8名在42内，不额外加算。

已生成：

- 42/42条角色制作记录：`Reports/Skills/20261202-all-roster/manifest.json`。
- 34个新的 `Candidate_<编号>` 模型Prefab，位于 `Assets/Package_Unit/Low/Base/Candidate_*`。已有8名继续使用既有模型和技能。
- 新派生控制器和Idle/Walk/Attack动作，位于 `Assets/LittleGame/Art/SkillProduction`，保留各素材自身Humanoid/Generic，不改源Importer，不统一强转Generic。UnitMono关闭Root Motion，提供7个初始挂点。模型按预览高度1.18整理，这不是已确认的最终体型或导航/射程参数。
- 34×4＝136条新角色时间轴：`Assets/Package_Unit/Timeline/Base/candidate_*`。每名普攻和三个技能文件，均为**只有Attack动作的可编辑草稿**，没有编造伤害、治疗、投射物、回蓝或技能机制。
- 全清单168个编辑槽位＝原8名32槽＋新34名136槽。其中既有8名的8个被动仍打开配表，不伪造主动时间轴。
- `SkillProductionBuilder.cs` 中生产台UI已改成读完整42席清单，有编号/名称搜索、全量数量、候选归属标记、每槽编辑按钮。最后一次编译后**尚未重新打开并实际验收这个新版42席UI**，上一次用户看到/已打开的是旧8名版本。

注意：新Candidate模型与时间轴已放UnitPackage可解析目录，但没有新增单位/技能CSV、招募池、费用、属性、职业羁绊或正常运行绑定。**正常招募依旧只有8名，新34名不能声称已正常战斗。** 后续手机打包会涉及这些UnitPackage资源，未做体积评估或手机构建。外部特效库尚未迁入。

## 新增脚本与菜单

- `Assets/LittleGame/Client/Editor/FullRosterSkillProduction.cs`
  - `Little Game/Skills/Probe Full Roster Sources`
  - `Little Game/Skills/Prepare Full Roster For Authoring`
  - `Little Game/Skills/Repair Full Roster Assembly`
- `Assets/LittleGame/Client/Editor/FullRosterAuthoringValidation.cs`
  - `Little Game/Skills/Validate Full Roster Authoring`
- 生产台入口仍是 `Little Game/Skills/角色技能生产台`。

生成器默认不覆盖已存在模型或时间轴，保护后续手工编辑。修复菜单会专门重装H05/H09的Model及尝试补O02武器，不应在用户已经手改后无条件反复运行。

完整第一次生成曾超过MCP30秒响应超时，但Unity继续导入，随后完成。没有盲目重跑。后续看到超时应先查报告/Editor.log和生成进度。

## 装配修复及尚待核对处

- U05原BoneGuard试样只有静态网格、没有Animator，首次全量生成因此41/42。后改用同角色目录 `.../003_Undead_BoneGuard/skeleton_swordsman_animated.fbx`，其中有Humanoid Avatar及Idle/Walk/Attack1/Die；派生模型复用旧U05试样Roco材质。补生成后42/42。**尚未人工看新图确认和旧骨盾卫士外观/剑盾身份一致，不能先写成最终修复通过。** 对照旧图 `Reports/Design/20261201-unit-roster/unity/local/U05-reference.png`。
- H05/H09最初误沿用候选报告里的FaceReadable试样，随后修复菜单重装回PolyArt原深棕脸；可选暖棕肤色没有被默认确认为用户决定。需要看新图再核对材质及武器。
- O02模型来自已有身体试样；修复菜单尝试从原Berserker.prefab复制有效武器Renderer，按骨名/父骨重绑并复用Roco材质。**尚未看图验证持握、贴图、Renderer实际数量、逐帧跟随和左右手。** 菜单工具返回“已执行”不能单独证明菜单内部没有异常，必要时看Editor.log。
- 新角色的7个挂点是初始几何位置，尚未逐角色挂骨校准，不是最终手/口/武器出手点。

## 最新验证结果（停止前刚读到）

`Reports/Skills/20261202-all-roster/authoring-validation.json`：

- 42条记录，42配置检查通过，42均检测到Idle/Walk/Attack姿态变化。
- 每动作0～0.6秒每0.1秒直接SampleAnimation采样，共42×3×7＝882姿态；**不是连续Animator.Update播放、完整循环、逐星级或实战验收**。
- 126张实际隔离Unity Game类型相机图已生成：`Reports/Skills/20261202-all-roster/images/<编号>-Idle|Walk|Attack.png`。沿用Roco与既有描边。本次还没有逐图人工视觉检查。
- 有缺失Generic曲线路径，必须继续调查，不能用“模型动了”掩盖：B02的Idle/Walk/Attack各1条；B06的Attack 1条；B07的Idle/Attack各1条。具体路径在报告中。
- 没有在这批新增模型后重跑正常战斗、逐星级或手机。
- 没有采集这批最终Console四类计数；此前8名阶段四类0不能外推到当前。最后的验证菜单结束了，没有已知仍在运行的长任务。

`source-probe.json`记录了42项源及U05两套FBX的Animator、Avatar、骨骼、Clip。

## 续接优先顺序

1. 先读最新AGENTS和本摘要，确认Unity MCP连接本工程。
2. 打开42席生产台，实际验证搜索、数量、各槽切换、源模型预览和未保存草稿保护；不要丢用户正在调整的技能。
3. 看126张新图，重点U05/O02/H05/H09；处理B02/B06/B07缺曲线路径。逐角色区分“编辑文件存在”“动画可用”“外观验收”“技能完成”“正常战斗通过”。
4. 完整42席继续推进，不能又缩回8名。新34名目前只是动作草稿，需要人工设计技能；正常招募/部署/升星/战斗接入仍待做。未确认的身份、数值不得冒认已批准。
5. 角色阶段完成后，再归档所有已参考/已授权特效到Assets/StreamingAssets及打包采集目录之外，登记来源、许可、预览和依赖。具体外部目录尚未选择，没有开始全库复制。

## 工具和并行工作区

Unity HTTP MCP `http://127.0.0.1:3833/mcp`。使用Tools/Preparation/smoke_mcp.py的rpc/tool，或capture_skill_review.py的connect/call/command；不要运行旧smoke脚本主测试。修改前确认unity_get_project_info.dataPath为E:/Project/little-game/Assets。当前工具列表没有直接Unity命名空间，HTTP可用。无需Computer Use。

另一路AI正在做VitePress手册，存在 `.gitignore`、AGENTS、Docs/README、Docs/.vitepress、Docs/Handbook、Reports/Docs、Tools/Docs、package.json/package-lock等修改。不要清理、覆盖或混当本轮新工作。首批技能操作说明曾补进Docs/Handbook/combat/skills.md，该页现在仍写8名，后续应按实际42席状态更新。手册工作流见AGENTS及Docs/Handbook/workflow.md。

本次停止前没有再做git add/commit/push，完整42席这批仍在工作区。最后已推送的提交仍是bf8e8300。不要把“已生成42席入口”写成“42名角色已完成技能/实战”。
