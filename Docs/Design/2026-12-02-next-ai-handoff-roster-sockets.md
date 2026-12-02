# 2026-12-02 U05与完整角色池挂点交接

用户因额度不足明确要求暂停、保存摘要。本轮只写交接，不再继续开发或验证。**全部改动仍未提交/推送，不要清理、reset或覆盖工作区。** 分支`dev`，HEAD及最后推送基线仍为`bf8e8300`。

## 目标与阅读顺序

继续完整42席，不缩回8名；每名普攻加三个固定技能，主动被动可混合。42席身份、种族职业、称号和数值仍不是全部确认。正常招募仍只有既有8名，新34名仍只有动作草稿，没有新增正式单位/技能CSV、招募、费用、属性或战斗绑定。源素材只读，不采购、不构建手机。角色阶段完成后再归档特效库，库必须位于打包目录之外。

先读最新AGENTS，再读本文件。上轮完整入口与编辑器修复见`Docs/Design/2026-12-02-full-roster-authoring-review.md`；更早生成交接见`Docs/Design/2026-12-02-next-ai-handoff.md`。本文件覆盖它们关于“U05仍缺贴图/所有新角色挂点仍固定几何位置”的旧状态，但不撤销其他限制。

## 已完成：U05恢复正确原目录骨架与外观

原来使用`skeleton_swordsman_animated.fbx`，其UV需要缺失BITGEM贴图，套Ally色板会彩色错贴。没有继续硬套贴图，也没有采购。

找到同一已授权AutoClash目录中之前未纳入制作的正确源：

`E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/003_Undead_BoneGuard/003_Undead_BoneGuard_1.FBX`

它有有效**Generic** Avatar和Idle/walk/Attack/Die/Run/Spawn，独立骨架、剑、盾。源文件只读复制到`Assets/LittleGame/Art/BoneGuardRecovery/Sources`，保留原Importer设置，仅改GUID隔离；也复制了静态`003_Undead_BoneGuard_2.FBX`作核对。源/复制SHA256一致，见`Reports/Skills/20261202-roster-sockets/source-recovery.json`。

新源UV可以正确使用既有Roco/Character的Ally色板，不是前一份缺BITGEM贴图模型的UV。实际查看恢复试样Idle/Attack原图：骨色、蓝灰甲、红眼、剑盾正常，与旧骨盾卫士方向一致。不是逐细节、逐星级或实战最终验收。

派生资源位于`Assets/LittleGame/Art/BoneGuardRecovery`：

- `U05-Recovered.prefab`、controller、Idle/Walk/Attack派生动作；清动画事件，Idle/Walk循环，保留原Generic。
- 已仅替换`Assets/Package_Unit/Low/Base/Candidate_U05/Candidate_U05.prefab`的Model，保留UnitMono和七个标准节点，关闭Root Motion。
- 替换前备份：`Reports/Skills/20261202-roster-sockets/preserved/Candidate_U05.prefab`。
- **四条U05技能草稿文件没有改写**，没有保存编辑器缓冲区。新动作时长Idle约1.966667s、Walk约0.966667s、Attack约1.333333s；具体技能命中/停顿/伤害仍未设计。尚未逐一重开这四槽检查自动归一时长和预览。
- `Reports/Skills/20261202-all-roster/input.json`和`manifest.json`的U05源及clipSelections已更新为恢复试样，避免后续生成又指回错误源。视觉状态`visual-review.json`已解除“缺贴图阻塞”，仍提示挂点/技能待精调。
- 完整42配置/动画检查在替换U05后已重跑：42通过、无缺曲线路径、连续动作均检测变化。当前报告仍为`Reports/Skills/20261202-all-roster/authoring-validation.json`，总连续帧5171；U05本身Idle/Walk/Attack分别61/31/42帧，外层根漂移0。**这是挂点迁移前的全42重跑**；挂点迁移另有下述独立检查。
- 恢复图：`Reports/Skills/20261202-roster-sockets/images/U05-recovered-Idle|Walk|Attack.png`；全量images的U05三图也已更新。

## 已完成：新34名挂点从固定几何位置迁到骨骼

新工具：`Assets/LittleGame/Client/Editor/RosterSocketPreparation.cs`。

制作计划`Reports/Skills/20261202-roster-sockets/socket-plan.json`共34名，只针对Candidate，不改已有8名。明确指定Generic骨名或Humanoid映射；E02选骑手的`...001`骨而非坐骑，猫兽/龟的手槽对应前足、章鱼对应前侧触手等。Root保留单位根，BodyCenter/Spine跟随躯干，Head/手槽跟随实际对应骨。

已执行`Attach Candidate Anatomical Sockets`：

- 34项全部处理，共202个解剖挂点迁移，局部位置0、旋转identity；每名Root仍为单位根。
- **这是骨骼枢轴绑定，不是最终剑尖、弓口、法杖尖或嘴部发射偏移校准。** Custom1当前多为右手/口部骨枢轴，不能宣称最终出手点通过。
- 蟹怪S03的左右肢体归属有歧义，LeftHand/RightHand两个节点仍保留原几何位置，明确待定，没有把同一只巨螯凑成双手；S03其余四个解剖点已挂骨。
- 只在七个节点仍完全匹配初始生成默认值且父级仍为单位根时才迁移，用户手改会整角色跳过。首次处理前备份每个Prefab到`preserved-sockets/<编号>.prefab`；已有备份会阻止重复覆盖。
- 机器结果：`socket-attachment.json`34项、202附着、无失败/手改跳过；`socket-follow-validation.json`34/34跟随检查通过。
- 每个节点按Idle/Walk/Attack完整片段各31点，共93点，记录父级、到指定骨距离与不同世界位置。所有指定挂骨点距离为0；检查证明跟随，不证明艺术位置精确。238标准节点中34Root和S03两待定手点单列，不能把202写成“全部238完成精调”。

## 新菜单与重复执行风险

`Little Game/Skills/`下：

- `Probe Roster Socket Sources`：扫描42模型及U05恢复源，报告`source-probe.json`。初版误把粒子Renderer当MeshFilter导致两次MissingComponentException，已过滤修正并成功生成报告；历史错误没有抹掉。
- `Build Bone Guard Recovery Trial`：仅缺文件时生成恢复试样，并截图。
- `Apply Bone Guard Recovered Model`：已执行；备份存在时拒绝重复执行，不要盲目重跑。
- `Attach Candidate Anatomical Sockets`：已执行；保留已处理/手改模型，不应重建覆盖。
- `Validate Candidate Socket Follow`：已执行成功，只有采样与报告。
- `Capture Candidate Socket Review`：**代码已加入，尚未成功执行或验收**。打算生成每名3张带球形彩色节点标识的图；调用时遇脚本Domain Reload短暂断开，未运行。`Reports/Skills/20261202-roster-sockets/sockets`当前0图，`socket-sheets`也没有有效图，不要写成视觉通过。

彩色节点图计划：Root白、BodyCenter青、Head黄、Spine品红、LeftHand蓝、RightHand红、Custom1绿。标记只在临时PreviewRenderUtility场景，不应保存进Prefab或运行资源。

**不要运行旧`Repair Full Roster Assembly`菜单**：它会重建H05/H09 Model，可能破坏刚挂骨节点。当前`Prepare Full Roster For Authoring`默认不覆盖已有Prefab/时间轴；有用户手工内容也不能盲目重跑修复。

## 连接与停止时环境

HTTP MCP仍为`http://127.0.0.1:3833/mcp`，本轮可发现原生`mcp__little_game__unity_*`工具，优先使用。已核对目标`E:/Project/little-game/Assets`，PID30504，连接id`f7a29addd6634d29b8ccbb6657e49082`，Combat未脏、未Play、GameView540×960，技能编辑器起始关闭，没有打开或丢弃用户草稿。

用户手动重新连接后正常。脚本修改/编译触发Domain Reload会短暂断开，日志有自动重连；先等待并查`unity_list_editors`/编译状态，不要立即认定用户连接坏了。菜单返回“已执行”不证明内部成功，应看报告和Console。

Computer Use备用窗口工具`@oai/sky list_windows`两次及reset后都超时，未进行任何Windows输入，不必继续依赖它。HTTP/原生MCP后来均可用。

停止前最新日志看到11:01:28左右脚本重载（新增节点截图菜单），随后截图菜单返回“没有已连接的Unity Editor”。**最新一版截图代码尚无重载后编译确认，本轮也未采最终Console四类计数。** 之前上轮的四类0不能外推；本轮历史有上述探针两次异常，已修但没有最终清日志复测。

## 文档与运行中的命令

已更新`Docs/Handbook/combat/skills.md`：U05外观恢复、202挂点及S03待定、实际出手偏移未完成。已在`Docs/Art-Resource-Catalog.md`补正确U05源和处理边界。

`npm run docs:build`在用户提出暂停时仍运行，保存摘要期间已自然结束：exit 0，36页链接/图片/概率检查及VitePress构建通过，输出`build complete in 49.19s`。原session 6253已收取并关闭，**没有仍运行的命令会话，也未浏览最新手册布局**。构建通过不等于布局人工验收完成；无需为保存本摘要启动新验证。

没有git add/commit/push。并行手册工作区仍保留；不要覆盖其他AI文件或把所有改动归本轮。没有正常战斗、逐星级或手机重跑，没有特效归档。

## 续接顺序

1. 用户恢复后确认MCP工程、编译、草稿和Console；检查上次构建是否结束。
2. 运行节点截图菜单，确认实际生成102图，逐角色检查202枢轴与模型对应，优先S03蟹怪、E02骑手、U05、O02和U09。查S03真实肢体后再决定左右手槽，不凑数。
3. 逐一打开U05四槽，核对新Generic源、动作时长及保存保护，不覆盖现有手工时间轴。抽查迁移节点在真实技能预览下也跟随；现有8名原挂点保持。
4. O02继续检查完整动作两手持握和剑尖偏移。U09源选的是明确名为`Projectile Attack`的片段，前扑低头是源动作采样，尚未完整复核或改片段，不能直接换成任意动作或宣称施法完成。
5. 继续完整42席逐技能编排及最终正常招募/部署/升星/战斗接入；先处理实际动作与出手点，身份和数值待定不冒认已批准。角色阶段完成后才归档外部特效库，放打包目录之外。
