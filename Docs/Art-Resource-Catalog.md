# 美术资源来源与单位选型

## 2026年12月1日 非人形英雄与进化造型盘点

- 用户要求完整考虑授权模型作英雄，扩充种族职业，关注海螺、稻草人三阶段。授权沿用本地PELibDemo与AutoClash，不再反复索取同一包；付费外部缺口先给具体候选，由用户决定/提供。
- 只读核对PELibDemo Cute Series八家族24份角色prefab及各自动作，Shell/Spike/Hermit King、Practice/Target/Training Dummy等可作一至三星候选；原始路径、prefab SHA256和动作文件名保存于 Reports/Design/20261201-unit-roster/source-inventory.json。AutoClash同名包不重复计数。每条链建议算一个可招募身份；现有敌方使用高阶外观不自动等于其游戏星级。
- 新补充既有授权AutoClash内的准确入口：Assets/Assets/RPG Monster Wave Polyart、RPGMonsterWave02Polyart、Ghost Cute Series、Spook Cute Series、Spider King Cute Series。查到鼠刺客、蟹怪、眼魔、幽魂、黑骑士、植物、蜘蛛等prefab；Default与MaskTint不重复计数。Characters/BoneGuard没有prefab但有模型，不能标为现成可运行英雄。Zelda/Model为21模型，PELibDemo TinyHero ModularCharacters为24 prefab，仍需逐个画面对照。
- 官方原作者产品说明和预览：https://www.meshtint.com/products/monsters-ultimate-pack-02-cute-series ，商店入口 https://assetstore.unity.com/packages/3d/characters/creatures/monsters-ultimate-pack-02-cute-series-179083 。用于与本地内容、三阶段分组核对，不购买重复包。包内进化PDF仅展示通用概念，截图中的Egg/Shade/Shadow不算本地Pack02新增角色。
- 外部补缺候选为同作者 https://www.meshtint.com/collections/ultimate-packs-cute-series/products/monsters-ultimate-pack-01-cute-series （查询作者标价US$139.99，蝙蝠/幽灵/蜘蛛等，本地已有部分散件）；https://www.meshtint.com/collections/ultimate-packs-cute-series/products/monsters-ultimate-pack-03-cute-series （US$121.90，猫/狗/鼹鼠等）。价格为2026-12-01页面值，后续获取前复核；仅只读筛选，无下载、付款、账号操作或新增授权结论。作者合集 https://www.meshtint.com/collections/ultimate-packs-cute-series ，浏览到Pack05但不列当前补缺推荐。没有使用非官方转载下载。
- 海族名称与全队魔抗参考：https://website-qa-zzq2.dragonest.com/zh-cn/charactor/detail/e52b47ad2e9 。仅用于机制比较，不照搬其百分比到本项目防御数值公式。
- 汇总方案、24名候选、当前7人口限制、亡灵最后单位复活结算分析见 Docs/Design/2026-12-01-unit-roster-and-synergies.md。新增候选只做文件与机制分析，未迁入/运行验收，未改动外部源工程、运行CSV或构建手机。

## 2026-12-01 人类羁绊机制只读参考

### 同日补充：四职业羁绊

- 用户进一步要求核对人类、战士、法师、刺客、射手全部五类。官网公开英雄库 https://website-qa-zzq2.dragonest.com/zh-cn/charactor ，对应潜行者与猎人；官网快照和2026社区资料数值不一致，不能宣称已核验当前游戏内完整数值。
- 官网魔力之源：https://website-qa-zzq2.dragonest.com/zh-cn/charactor/detail/e52b47ad454 ，人族3/6档胜利存活获得经验书；回蓝是该棋子唤醒技能，页面列每2秒12法力。法师3/6/9档降低全敌魔抗40%/95%/105%，9档追加魔法伤害冻结。此为官网页面快照，非当前客户端确认。
- 官网海盗船长：https://website-qa-zzq2.dragonest.com/zh-cn/charactor/detail/e52b47ad4ce ，战士3/6/9档战士护甲+8/+16/+20，9档按护甲反弹纯粹伤害；同样仅官网快照。
- 官网幽影夜行者：https://website-qa-zzq2.dragonest.com/zh-cn/charactor/detail/e52b47ad1c8 ，潜行者3/6/9档普攻暴击概率15%/20%/30%，倍率3/4/5，首击强化；与后续公告不同。
- 官网矮人火枪手：https://website-qa-zzq2.dragonest.com/zh-cn/charactor/detail/e52b47aca9f ，猎人3/6/9档基础攻击+35/+90/+180及必中，9档队友加攻和击退；与2026社区资料的减甲型猎人不同。
- 较新第三方资料（页面标注2026-09-08）：https://autochesscommunity.com/en/wiki/heroes/pirate-captain 、https://autochesscommunity.com/en/wiki/heroes/the-source 、https://autochesscommunity.com/en/wiki/heroes/water-spirit 、https://autochesscommunity.com/en/wiki/heroes/dwarf-sniper 。分别记载战士低血护甲强化、法师额外法力特性、潜行者击杀再跳、猎人必中减甲与追击。只读对照，不作为本项目确认方案或当前客户端验收。

- 用户要求参考多多自走棋，指定本项目人类羁绊向增加法力设计；方式、对象与数值未确认，未改代码或 CSV。
- 多多自走棋运营答疑：https://www.taptap.cn/moment/36886135934291809 ，公开搜索索引记载人类羁绊经验书及突破人口等级上限；页面正文访问不完整，不作为当前完整档位数值依据。
- 多多自走棋运营体验服公告：https://www.taptap.cn/moment/803693101771129600 ，人类[6]移除主客场判定，未提供完整人类效果。社区资料 https://autochesscommunity.com/en/wiki/heroes/the-source 将人类描述为3/6档经验收益，魔力之源则有独立回蓝技能；属于第三方资料，不能当作已在当前客户端核验。
- 战歌竞技场「战歌学院」2019-10-22人类篇：https://www.taptap.cn/moment/15223674319668424 ，该历史说明列2人类全体每秒恢复5魔法值、4人类施法后25%刷新冷却并恢复100法力、6人类刷新率50%。这是战歌竞技场的历史版本资料，不是多多自走棋当前设定，也不是本项目已确认参数。
- 所有来源仅供机制比较，未迁入文案、代码、美术或商标，未做外部游戏客户端实测。

## 2026-12-01 UGUI Overlay 与半透明混合参考

- 旧技术来源为已授权参考的 `F:/Git/kabu_mobile/demo/client-demo`，Unity `2022.3.62f3c1 (1623fc0bbb97)`。只读查看 `Assets/Scripts/AOT/Launcher/AOTFairyGUILauncher.cs`、`Assets/Scripts/client-shared/Rendering/Runtime/GammaUi/GammaUiCameraUtil.cs` 和本地 URP 的 `Runtime/KabuGammaUiOutput.cs`、`Runtime/Passes/FinalBlitPass.cs`。旧方案为 FairyGUI Stage / 相机绑定 UI 保持 Linear 场景，将最终世界颜色编码到屏幕尺寸的 RGBA8 UNorm 目标，在其上做 Gamma UI 混合并输出。该路线需要 Stage 注册、URP 补丁及匹配的 UI shader。本任务未复制旧代码或切换运行渲染路径。
- 附加只读技术依据为 Unity [2022.3 Canvas](https://docs.unity3d.com/2022.3/Documentation/Manual/class-Canvas.html)、[URP 14 Render Scale](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/manual/universalrp-asset.html)、[2022.3 Linear / Gamma 工作流](https://docs.unity3d.com/2022.3/Documentation/Manual/LinearRendering-LinearOrGammaWorkflow.html)。Screen Space Overlay 的屏幕分辨率与 Alpha 混合使用的颜色空间需要分别验证。当前项目源码用 Screen Space Camera / URP HudCamera，管线 Render Scale 配表为 1。本次无新资源下载和设备实测。


## 2026-12-01 HUD双方案实际接入

用户明确要求授权素材、生图两种方案都试。A继续复用已授权PELibDemo Fantasy RPG Component/Button/btn_rectangle_01_n_brown.png（KitBronze）、Frame/frame_itemframe_00_frame_gold.png（KitFrame）、Icon_ItemIcons_(Original)/icon_itemicon_moneybag.png（MoneyBag）；只读复制并保留图像，适配本项目Sprite九宫格。B使用内置OpenAI image_gen，以已认可hud-style-v2-concept.png作风格参考，分别生成空白GenBronze、中心透明GenFrame、空白GenSlot，作为真实UI部件接入CombatUI，文字/价格/头像不烘焙。没有引入外部模型、网络素材或新的第三方业务代码。三个生成图未用程序重新绘图/抠图；Sprite切片、密度和UGUI填色适配运行布局。源文件、完整哈希、导入边距与提示词见Reports/Design/20261201-hud-ab。Generated当前更接近概念图，但没有像素级还原或真机性能结论；两方案均在Unity实际截图和共用pointer操作，三种GameView尺寸验收后恢复540×960。详见Docs/Design/2026-12-01-hud-artwork-comparison.md。


## 2026-12-01 战斗HUD整体概念图

用户要求先分析整体UI并开始改版。来源为内置OpenAI image_gen（ui-mockup），参考本工程09-banner-ready.png与06-circle-open.png生成双状态设计图，保存在Reports/Design/20261201-hud-style/hud-style-v2-concept.png。仅作内部视觉方向参考，尚未用于Unity运行，未引入外部模型/贴图/代码或新增付费素材；图内文字和示例数据不能覆盖配表/确认玩法。正式实施仍优先复用已授权PELibDemo Sprite。生成提示词随报告保存，尚未作Unity或手机验证。

## 2026-12-01 开战战旗按钮

用户要求自行找资源替换旧蓝色开战按钮。继续复用已授权PELibDemo Fantasy RPG：`Component/Label/label_ribbon_01_Demo.png` 红色卷边战旗与 `Component/Icon_ItemIcons_(Original)/icon_itemicon_battle.png` 交叉双剑，复制为CombatUI/BattleBanner、BattleSwords，新GUID，保留原始Sprite九宫格边距。未修改外部工程、无新增付费或网络依赖。精确路径、SHA256见 `Reports/Combat/20261201-wave-upgrade/battle-button-source.json`。Unity检查空军团暗态、上阵后可开战、标题字符实际生成、按下缩放、取消及松手真正开战；未验证手机。


## 2026-12-01 圆形招募入口与透明弹窗

用户要求招募入口移至候补上方右侧、改圆形并从按钮展开/收回。继续使用2026-11-24已授权的 `E:/Project/PELibDemo/Assets/Art/3RD_UI/GUI PRO Kit/GUI PRO Kit - Fantasy RPG/ResourcesData/Sprites`：只读检查 `Component/Button/btn_circle_01_purple.png`、`btn_circle_02.png`、多个圆形Frame后，选用 `Component/Frame/frame_iconframe_circle_01_s.png` 金边深靛圆框，原图复制至 `Assets/LittleGame/Resources/CombatUI/RecruitCircle.png`，新GUID、Single Sprite、不切片拉伸。复用已有Helmet图标。无新增付费依赖、网络来源或授权要求；未修改源工程。精确路径与SHA256见 `Reports/Combat/20261201-wave-upgrade/recruit-circle-source.json`。Unity 540×960检查圆形比例、透明边角命中和按钮出入动画；未检查手机包。半透明招募底衬覆盖此前不透明方案，内衬alpha0.42、外层遮罩alpha0.14。


## 2026-11-30 招募弹窗视觉收尾

继续复用已登记的 `Assets/LittleGame/Resources/CombatUI` 中 Panel、Card、ButtonDark、ButtonGold、Helmet，英雄头像来自 UnitPackage/Portrait。增加的深靛实心内衬、分隔线和品质线由现有UGUI Image组成，无新增外部资源、授权或付费依赖。实际卡面、售出、余额不足和常驻底栏在Unity GameView 540×960检查，记录见 `Reports/Combat/20261130-recruitment-ui`；不作为手机验证。

## 2026-11-30 金币与招募策划参考

- OP.GG TFT Gold & XP：https://op.gg/tft/game-guide/gold-xp 。2026-11-30只读查阅回合收入、利息与连胜败收入结构，用于金币/转盘/装备策划比较。该站属于第三方资料，赛季数值不作为本项目平衡结论，不引入代码、图片或素材、不新增付费。研究与提案见 `Docs/Design/2026-11-30-economy-and-recruit-review.md`，经济系统尚未实现。用户另以自走棋1～5费品质、随人口调整出率为机制参考，不涉及提取任何外部游戏内容或资产。

更新：2026-11-30。用途：供后续对话持续查阅、补充资源入口与选型依据。本目录同时保存初选和后续接入记录；各阶段验证范围以对应记录为准。

## 持续维护约定

### 2026-11-27 Android 黑屏技术依据与资源路径更新

- 来源：HybridCLR 官方 [常见错误](https://www.hybridclr.cn/docs/help/commonerrors)、[MonoBehaviour 支持](https://www.hybridclr.cn/docs/basic/monobehaviour)，2026-11-27 只读核查，未迁入第三方代码或素材。适用对象为热更脚本挂载资源的 Android 打包与加载。
- 首次新包实测：Samsung SM-G9550 / Android 7.0 / ARM64，七个内置包和四个热更 DLL 已加载；原 Resources 单位外观与 UnitMono 报脚本缺失及序列化布局不一致，主包描边 Feature 同样存在热更程序集启动时序问题，随后捕获 SIGSEGV。证据：Reports/Mobile/black-screen-20261127/new-package-full.txt。
- 外观迁移至 Assets/Package_Unit/Appearance/Base，运行时地址 Appearance/{Role}；模型以 Package_Unit/Low/Base 为唯一构建产出。旧 Resources 模型移出原生 Resources 至 Art/UnitGenerated/Models，保留 GUID，外观引用已改为包内标准模型。下文旧的双份生成说明由本条覆盖。
- RocoCharacterOutlineFeature 连同 meta 移至 Assets/Scripts/Shared/Rendering，使主包 URP 配置在热更加载前即可恢复 AOT 脚本。修复后的真机验证结论以本次验收报告为准。

用户后续提供的新路径、网站、资源包、链接或美术参考，必须在当次工作中自动补入本目录和根 AGENTS.md 的来源登记，不等待再次提醒。记录提出日期、准确入口、授权原意、获取状态、用途、风险和验证阶段；重复入口合并，旧判断保留变更原因。参考不等于使用授权；本地存在不等于已导入或运行通过。

只读检查外部资源工程，按需复制模型、动作、材质、贴图及必要依赖，不整库搬迁，不修改源工程。资源进入当前工程后保留出处与修改记录；需要付款、账号操作或额外授权时，只请求最小必要协助。

## 统一获取入口

| 来源 | 入口 | 授权与当前状态 |
| --- | --- | --- |
| 当前项目 | `E:\Project\little-game\Assets\LittleGame\Resources` | CombatCharacters 已有 KayKit 四名角色及部分动作；Courtyard 已有庭院资源。既有验证见 Combat-Handoff.md，不套用到新候选 |
| 素材收藏室 | `E:\Art\material-vault`；https://myassetroom.com | 用户自有素材目录项目；目录不等于全部资源均为自有版权。只读检索 libraries 下 catalog、previews、downloads 与来源记录 |
| AutoClash | `E:\Project\AutoClash_20210125\AutoClash1` | 2026-11-24 用户确认资源可用，不再反复核对商用授权；仍需技术验证 |
| PELibDemo | `E:\Project\PELibDemo` | 2026-11-24 用户明确其中多组模型可以使用；不扩张为任意代码、SDK或网络服务授权 |
| 架构与工具参考 | `F:\Git\kabu_mobile\demo`；历史路径 `E:\Git\demo` | 已授权技术参考，路径/版本使用前确认；不自动视为所有第三方美术均获授权 |
| 玩法与镜头参考 | `E:\Project\bump` | 2026-11-24 用户新增为玩法/横向推进与战斗体验参考工程（只读检查）；未获美术资源或代码使用授权，不搬入素材 |
| 避障算法参考 | `E:\Project\AnimalBattle` | 2026-11-25 用户新增为避障插件参考工程（只读检查）；`Assets/RVO/RVO/src` 内为 Apache License 2.0 开源 RVO2 Library C#（UNC Chapel Hill），仅适配其开源 ORCA/RVO2 算法至本工程纯规则层，不搬入其他美术资源或业务代码 |
| 旧横板动作移动/AI参考 | `E:\Project\射雕1.9版本\Client` | 2026-11-25 用户提供旧作参考，要求分析移动、阻挡和 AI 并评估不用 RVO 的方案；仅授权只读分析，未授权迁入代码/美术。目录可访问，ProjectVersion 为 Unity 5.6.6f2，已完成 Character/Move、Character/AI、CharBodyController、Physics2D 碰撞矩阵及角色数据的静态分析；不运行、升级或修改源工程。 |
| 真机调试工具参考 | F:/Git/kabu_mobile/ClientExpress | 2026-11-26 用户要求只读分析。Unity 2022.3.62f3c1，已定位 Assets/3rd/StompyRobot/SRDebugger 和依赖 SRF，以及 GM 调试入口。源码可读，第三方插件迁入与运行验证均未执行。 |
| 角色绑点工具参考 | `F:/Git/kabu_mobile/client-assets` | 2026-11-30 用户指定为工具参考。已静态核查 `Assets/Editor/MonsterEditor` 的源码和绑点数据样例。 |
| Unity Asset Store | https://assetstore.unity.com | 可自主筛选；付费由用户决定并提供，不代付款；优先查本地是否已有同包 |
| 作者网站与其他网络来源 | Kay Lousberg、Quaternius、Synty、itch.io 等 | 保留原始作者链接，区分免费、EXTRA、SOURCE，按具体来源核对许可；不从不明转载站获取付费包 |

## ClientExpress 真机调试参考

本地 SRDebugger 的 README 标明 1.13 系列与 Unity 2022.3.62 起的支持基线。StandardConsoleService 监听 Unity 的线程安全日志回调，面板可筛选日志、查看堆栈和复制内容。项目从 HotUpdate_Main 的 GM 调试页打开面板。该入口依赖业务模块已启动，无法用于观察进战斗前的挂起。插件另有早期自动初始化能力，后续如接入应从 AOT 提供开发包入口，原生闪退仍通过 ADB 捕获。SRDebugger 采用商店资产条款，SRF 单独附 MIT 许可。仅核查本地源码与配置，未运行或修改参考工程。

## 2026-11-30 角色编辑器与绑点工具参考

- 本地参考 `F:/Git/kabu_mobile/client-assets` 可读，检查时 HEAD 为 `fbe4047ab722b70ced42d88fa12833aecb40adfb`。入口 `Assets/Editor/MonsterEditor/MonsterEditorWindow.cs` 注册 `Kabu/怪物编辑器`，其中 `MonsterNodeBindTab.cs` 支持选择单位预制体、手动指定节点、自动补齐及读写同目录 `{预制体名}_Node_Data.json`。文件记录 `UnitNodeType` 和目标 Transform 的相对路径。样例位于 `Assets/Package_Unit/Unit/Low/OnDemand/mt_001/mt_001_Node_Data.json`。
- 本工程已有 `UnitMono.UnitNodeDatas`、`UnitMonoBinder` 和生成默认点位的 `UnitAssetBuilder`，当前实战从 UnitPackage 预制体读取绑点。技能编辑器可引用绑点并读取可选 JSON。项目源码中未找到独立的角色绑点窗口。若实现工具，应确保技能预览与实战读取同一份绑定，且角色资源重建后能保留手工调整。参考窗口使用 Odin，源码还记载了该版本下拉控件的兼容性问题。
- 核查范围为静态源码和数据样例。参考工程未运行或修改，代码及资源未迁入。

## 本次玩法的美术需求

我方：盾卫、风弓手、雷法师、冰法师。敌方：步兵、疾行狼、重甲兵、治疗师、石甲巨像。三兵合成最高三星，二星有技能分支。

优先保证竖屏俯视下的轮廓、兵种和敌我辨识；雷/冰法师不只靠细微颜色区分。升星可用装备、头饰、体态或明确特效形成差异，不要求每星重新做完整模型。至少核对待机、移动、攻击/施法、受击、死亡；盾卫另查防御，首领另查蓄力与重击。动作文件存在不代表挂点、发射、命中、脚底和实际规则时序已正确。

## PELibDemo 静态检查

源工程版本 Unity 2021.3.33f1；manifest 的 URP 为 12.1.13。当前目标为 Unity 2022.3.62f3c1、URP 14.0.12、Linear，不能直接认定 shader 兼容。Assets 中共发现 1,382 个 FBX、5 个 GLB、2,604 个 prefab；包含动作、武器、场景与特效，绝不是独立角色数量。机器清单见 `Reports/Art/2026-11-24-resource-inventory.json`。

### 首选试样：RPGTinyHeroWavePBR

- 路径：`E:\Project\PELibDemo\Assets\Art\3D\RPGTinyHeroWavePBR`。这正是前轮商店候选 RPG Tiny Hero Wave PBR 的同名本地资源，已无需再请求用户购买/提供；具体包版本不由名称推断。
- 有 `Prefab/ModularCharacters/MC01.prefab` 至 `MC24.prefab`，以及 MaskTintCharacters、HeadParts、Weapons。24个预制体不等于24个职业，具体装配仍待画面对照。
- 动作目录共8类：BowAndArrow、DoubleSword、MagicWand、NoWeapon、SingleSword、Spear、SwordAndShield、TwoHandSword。分别发现23、23、24、35、23、23、23、23个 FBX；以上197个仅为八类动作目录的根层FBX数量，未包含 InPlace/RootMotion 子目录；后续接入已找到并提取所需 InPlace 移动动作。不是全包动作总数，也不等于 AnimationClip 数量。
- 优先映射：盾卫→剑盾；风弓手→弓箭；雷/冰法师→法杖，利用模块装备和配色区分；步兵/重甲兵→同族轻重装，治疗师→单独装配并验证施法。
- 比现有 KayKit 更值得优先试样的原因是模块化外观、弓箭/剑盾/法杖动作目录齐全，能支持升星差异；不是已经认定画面品质更好。
- 材质同时引用 URP Lit、自定义 PBRMaskTint 和内置材质。部分 URP Lit 指向源工程其他目录中的 shader（`Assets/Art/StylizedFantasyFxPack/Shader/Lit.shader`），直接只复制模型目录会有依赖风险。迁入时重建/适配目标材质，不覆盖当前 URP shader。
- 待查：蒙皮面数、骨骼与材质数、模块多 renderer 开销、装备挂点、MaskTint 在 URP14 的效果、阴影与俯视比例、手机性能。

### 配套怪物与其他组

- `Assets/Art/3D/Monsters Ultimate Pack 02 Cute Series`：446个 FBX，31个 prefab、25个 controller。发现狼、幼狼、狼人、龙、植物、蛇、训练假人等模型；动作和变体占大量文件，不按446个怪物计。
- 狼对应疾行狼；可与 AutoClash 的同名包比较哈希、动作与贴图，避免重复导入。同包名称不等于文件完全相同。
- `Assets/Art/3D/Hovl Studio`：219个 prefab，主要为特效候选，供雷、冰、投射物演出筛选，不算角色包。
- `Assets/Art/3D/Sci Fi Hexagon Battlefields Cute Series`：科幻主题，当前遗迹奇幻方向优先级低。
- `Assets/Art/KayKit_Adventurers_1.0_FREE`：已有另一份旧版 KayKit；当前项目来自素材网的 Free 2.0，不建议用旧版覆盖现有角色和骨架。
- `Assets/Art/Hero`、`Monster` 主要是 PNG 与图集；`Pixelazia Monsters` 是精灵表、500个 .anim 和100个 prefab 的2D体系，不作为本轮3D单位主方案。Character/Characters 目录主要是鸡与火球，也不能由目录名认定为军团角色库。

## AutoClash 与素材网统一对比

| 资源 | 精确位置 | 用途与限制 |
| --- | --- | --- |
| AutoClash 骑士/法师 | `Assets/Assets/Zelda/Model`、`Animation` | KnightSK、HeavyKnightSK、FootmanSK、MageSK、BattleMageSK、WizardSK 等21个模型；动画目录有234个FBX。已有 people.jpg 外观预览；兵种覆盖仍按具体模型和动作核对，不能由文件夹名称判断来源 |
| AutoClash 石头人 | `Assets/Assets/Characters/052_Golem_StoneGolem` | GolemMesh、052_Stone Golem.prefab、controller；有两种攻击、受击、死亡、待机、跑走等动作文件。石甲巨像优先候选；需验证比例、材质、蓄力演出 |
| AutoClash 狼 | `Assets/Assets/Monsters Ultimate Pack 02 Cute Series/Wolf Cute Series` | 有 Wolf.prefab、controller，奔跑、咬击、扑击、受伤、死亡等FBX，优先于缺战斗动作的独立狼 |
| AutoClash 骷髅/兽人 | `Assets/Assets/Characters` | UndeadWarrior、BoneGuard、Lich、Grunt、Warlock 等成组目录，可作敌方备选；与我方系列的比例需对照 |
| 素材网 KayKit | `libraries/kaykit/downloads/adventurers-free-2.0.zip`、`skeletons-free-1.1.zip`、`character-animations-free-1.1.zip` | 本地已缓存；当前项目已用其中部分资源。骷髅免费版4种基础角色，巨型骷髅与死灵法师属于 EXTRA，不把宣传图当免费包内容 |
| 素材网 Polyfork 狼 | `libraries/polyfork/downloads/wolf-base.zip` | 实查GLB有1套skin、3个动画 Idle/Walk/Run，缺攻击、受击、死亡，低于已有完整动作狼的优先级 |
| 素材网 Polyfork 石傀儡 | `libraries/polyfork/downloads/stone-golem-miniature-6a84b6.zip` | 实查GLB无skin、无动画，适合摆件参考，不直接充当已可用战斗首领 |
| 素材网 Polyfork 骑士 | `libraries/polyfork/downloads/armoured-knight-hero-07121f.zip` | 实查GLB有skin但无动画；skin数量不是骨骼数，仍需动作适配 |
| 素材网 Quaternius | `libraries/quaternius` | Ultimate Monsters 有目录/预览，历史缓存记录为上游下载配额限制；当前是否恢复需另查。其他基础人体/通用动画包不能当作现成奇幻兵种 |

## 网络候选的保留入口

以下为2026-11-24前轮官方页面查询结果，价格与版本属于当时记录，购买前重新核对。

- Synty POLYGON MINI Fantasy Characters：https://syntystore.com/products/polygon-mini-fantasy-characters-pack 。当时 US$39.99，官方列60个角色、支持 Unity2022.3/URP，但明确不含动画；包括其他题材，不能全算本游戏兵种。保留为统一角色替代方案。
- Toon RTS Units：https://assetstore.unity.com/packages/3d/characters/toon-rts-units-67948 。当时 US$25；新版页面Unity6，目标2022.3需核对可得版本，不建议未经试样直接购买。
- RPG Tiny Hero Wave PBR：https://assetstore.unity.com/packages/3d/characters/humanoids/rpg-tiny-hero-wave-pbr-228701 。前轮标价US$45；现已发现PELibDemo本地包，移出待索取清单。
- Mini Legion Rock Golem：https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/mini-legion-rock-golem-pbr-hp-polyart-94707 。免费、老版本；优先检查已授权本地石头人，避免重复获取。
- KayKit：https://kaylousberg.itch.io/kaykit-adventurers 、https://kaylousberg.itch.io/kaykit-skeletons 。免费与EXTRA/SOURCE分开；后两者前轮页面分别为US$7.95/11.95起。
- Quaternius：https://quaternius.com/packs/ultimatemonsters.html 。官方声明50个动画怪物、CC0；尚未本地逐一验证。

## 综合结论与后续验证顺序

1. 优先以 PELibDemo RPGTinyHeroWavePBR 做我方剑盾、弓箭、雷/冰法师四种代表试样，并检查一至三星装配差异；保持当前 KayKit 为已接入的对照方案。
2. 疾行狼比较两工程已有同名狼包；石甲巨像优先 AutoClash StoneGolem；普通敌人与治疗师尽量从统一人形或骷髅/兽人系列配齐。
3. 在同一庭院、手机竖屏镜头、相同光照下比较轮廓、尺度、遮挡和职业区分，再决定最终组合。模块化不自动代表比简单模型更省性能。
4. 仅提取必要依赖，验证URP14材质、骨架/动作/武器挂点和规则事件时序；检查编译、Play、正常玩法与Console，再按项目流程做最新APK与真机检查。

本任务仅进行选材及规则文档维护，未修改玩法、输入或MCP接口，因此本轮MCP无需修改。未将静态文件检查写成游戏内运行通过。

## 2026-11-27 敌方怪物阵容

- 普通敌人统一使用 `Monsters Ultimate Pack 02 Cute Series`。用户随后确认首领可以沿用 AutoClash 石甲巨像。此条更新前期人形敌人及 Cute Series 龙首领候选。
- 狼人 `Werewolf`、重甲寄居蟹 `Hermit King` 和向日葵妖精 `Sunflower Fairy` 取自已授权的 AutoClash 同名包。实际迁入的 21 个模型、动作和贴图文件及哈希见 `Reports/Art/enemy-monster-sources.json`。疾行狼沿用已导入的 PELibDemo `T/Wolf Cute Series/FBX/Wolf.FBX`。
- 狼人、疾行狼、重甲寄居蟹、向日葵妖精和石甲巨像的目标表现高度分别为 1.20、1.00、1.25、1.10 和 2.45 米。疾行狼由 0.75 调至 1.00 米。复用现有 Roco 材质流程、UnitMono 挂点和战斗角色键，预制体同步生成到 `Resources/UnitModels` 和 `Package_Unit/Low/Base`。依靠规则事件结算，动作仍由原战斗流程触发。
- 动作骨架检查见 `Reports/Art/enemy-monster-build-validation.txt`。正常招募、布阵推进及第 3、5、6 波的 540×960 Unity GameView 截图见 `Reports/Art/enemy-monsters-20261127`。此轮验证范围为 Unity 编辑器。

## 2026-11-24 单位样品与 Demo 卡通渲染接入

用户新增授权：单位可以使用 Demo 工程的卡通渲染 Shader。实际入口为 `F:/Git/kabu_mobile/demo/client-demo-assets/Assets/Art/Shaders/Roco` 的 Roco_Character.shader、RocoCharacter.hlsl、RocoCharacterOutline.hlsl；配套描边 Feature 位于 client-demo 的 Rendering/Runtime/Outline。源工程只读。

- 迁入位置：`Assets/LittleGame/Shaders/Roco` 和客户端表现层中的 RocoCharacterOutlineFeature。移除源工程专用材质GUI及整块网格描边配置依赖；保留卡通明暗逻辑，补正交镜头像素描边宽度换算。源模型没有该Shader的ID染色图，关闭ID染色/AO依赖，使用现有固有色贴图。
- `Tools/Preparation/import_unit_samples.py` 记录提取文件、来源哈希与适配；`UnitAssetBuilder` 生成九类单位配置、精简预制体、独立动作资源和卡通材质。隐藏装配件、演示Animator与碰撞被移除，不让每个单位携带整套闲置装备。
- PELibDemo TinyHero 提供我方四职业及步兵/重甲兵/治疗师；狼来自 PELibDemo Cute Series；巨像使用 AutoClash 石头人的原预制体实际引用网格（Attack01_Golem_Anim.fbx 内网格），避免误用同目录旧 GolemMesh 的不同UV模型。
- `Reports/Art/unit-build-validation.txt` 记录实际骨架绑定、renderer、三角面及节点数；不是手机性能数据。运行采样见 `Reports/Art/unit-runtime-verification.json`，正常玩法回放记录见 `Reports/Combat/unity-verification.json`。Android 结果另见本轮交付说明/Reports/Mobile。
- 目前是角色样品接入；升星沿用现有比例与星级标识，尚未完成逐星专属套装。规则命中仍决定伤害，基础动作不回写结算，不把现有事件触发动作用作完整技能时序制作已完成的证明。

## 2026-11-24 整体UI改造与本轮验收范围变更

- 用户明确授权 `E:/Project/PELibDemo/Assets/Art` 内UI素材用于本项目，并要求整体改造界面。实际成套素材位于 `Art/3RD_UI`；`Art/GUI PRO Kit*` 同名根目录主要为目录/元数据，不误判为素材缺失。用户另明确本轮只要求Unity验证，无需安装手机，停止后续手机构建与安装。
- 统一选用 `3RD_UI/GUI PRO Kit/GUI PRO Kit - Fantasy RPG/ResourcesData/Sprites`，提取面板、按钮、卡片、兵种/战术图标等21张原图，保留九宫格边距；只引入图片，不引入源演示业务系统。来源哈希见 `Reports/Art/ui-source-migration.json`，复现工具 `Tools/Preparation/import_combat_ui.py`。
- 游戏实际使用 `Resources/CombatUI` 与 `CombatUiSkin`。重排标题、波次进度、城门血量和三路敌情；转盘改用兵种图标，候补区使用卡片；统一主按钮、战术指挥、分支/合成、奖励与确认弹窗的皮肤。重开、招募、分支和战术规则保持既有基线。
- 庭院调整为更中性的石材光照；单位减少头顶小字遮挡，弓手/法师的帽子颜色降饱和。巨像采用 `PolyartDefaultTex.png` 灰石图集，替代源工程红蓝敌方重染色图集；骨架与动作不变。
- MCP get_view 扩展1.0.3增加皮肤主题/缺失sprite统计与按钮宽高，仍通过共用pointer验证实际点击、起拖、取消、松手和确认。素材检查与游戏回放分开记录，不把编辑器数据当手机性能。

### 本轮最终Unity验收

- 脚本编译通过；`Reports/Combat/unity-verification.json`九组回归结论通过，覆盖正常12波获胜、少兵失败/重开、共用pointer点击/拖动/取消、分支和战术；10组UI布局的sprite、按钮范围/高度/无重叠检查通过。
- `Reports/Art/unit-final-verification.json`复核最终细环版本，正常操作至第六波、九类单位Shader、动作与规则暂停/恢复及Console四类0条通过；`units-boss-final.png`为最终实际GameView。
- 角色脚下的实心色盘已改成细阵营环，状态环独立显示；两者不加碰撞、不参与规则。
- 提取清单保留源文件与提取后哈希；四份源材质经Unity2022自动升级序列化，另记postUnityImportSha256，不误报为源工程被修改。21张UI原图文件哈希一致。
- 无提交、无推送。用户取消手机验收后未继续手机构建或安装；此前APK已过时，不用于交付最新UI。

## 2026-11-24 3D 技能时间轴、Demo 轨道编辑器与 Hovl Studio 实战特效接入

- 从 `F:/Git/kabu_mobile/demo/client-demo-assets/Assets/Scripts/Editor/TimelineEditor/TimeLineWindow` 直接迁入原版 `DMTimeArea.SimpleTimeArea` 轨道渲染引擎与 `EditorResources` 图标至 `Assets/LittleGame/Client/Editor/TimeLineWindow`，改造 `SkillTimelineEditorWindow`（`Little Game/Combat/Skill Timeline Editor`）支持缩放时间标尺、播放头/截止游标、多轨道彩色片段条、拖拽调时/缩放时长、关键帧菱形标记与前置连线、右侧属性编辑及 JSON 校验保存热重载。
- 单位战斗表现参考 Demo 客户端分层，拆分为 `CombatUnitActor`（标准挂点/动作/血条/状态环）、`CombatUnitRegistry`、`BattleActionRouter`、`BattleFloatingText` 与 `SkillTimelineDirector`；`UnitSkillBindings.json`（23 条规则）与 21 个技能 JSON 位于 `Assets/LittleGame/Resources/SkillTimelines/`。
- 从已授权 `E:/Project/PELibDemo/Assets/Art/3D/Hovl Studio` 按最小 GUID 依赖提取 18 个精选特效（共 199 文件，不含源演示脚本）至 `Assets/LittleGame/Art/SkillEffectsSources/HovlStudio`，哈希清单见 `Reports/Art/skill-effects-migration.json`；经 `SkillEffectAssetBuilder`（`Little Game/Combat/Build Skill Effects`）剥离碰撞体/刚体/灯光/音频并自动适配 73 份 URP 14 `Particles/Unlit` 材质，输出 39 个 `EffectId` 预制体至 `Assets/LittleGame/Resources/SkillEffects/`（构建日志 `Reports/Art/skill-effects-build.txt`）。


## 2026-11-25 旧横板动作工程移动与 AI 静态分析

入口 `E:\Project\射雕1.9版本\Client`（Unity 5.6.6f2）。授权仅只读分析，不迁入代码/美术。`AIController` 使用配置状态及条件连线；`AIBehaviorFindOpponent` 选目标及偏移落点，`AIBehaviorAround` 选前后侧位置并计时重选；`MoveBehaviorBase` 使用直接位移或 DOMoveX/Y，到点进入 EndMove 并切站立。主移动链路未发现真正的路径搜索，不能将 Around 视为障碍绕行。普通非障碍角色的物理盒设为 Hero 层，当前 Hero-Hero 碰撞矩阵关闭；角色 CanStop 配置有 88 条 TRUE、48 条 FALSE，阻挡能力不能脱离层矩阵理解。

适合借鉴：目标落点稳定、动作结束边界、行为状态分层；不直接照搬直线 Tween、随机偏移或关闭人物碰撞。当前推荐改为攻击站位预订、二维 A*、连续移动及阻挡等待，方案尚未实施。静态证据、当前客户端漏洞和验收要求：`Reports/Combat/side-scroller-movement-review-20261125.json`。技术文档参考：https://arongranberg.com/astar/documentation/stable/getstartedgrid.html （仅官方导航概念阅读，未下载、购买或接入该插件，无素材授权）。


## 2026-11-25 导航开源候选与需求澄清

用户最新明确不排斥RVO，允许按实际需求选算法和开源方案，不必沿用旧作；此前“不用RVO”的表述已被覆盖。以下来源均为技术研究，无美术授权、付费授权或运行时接入结论。

| 来源 | 已检查版本与许可证/依赖 | 当前验证与取舍 |
| --- | --- | --- |
| https://github.com/roy-t/AStar | `3d57efaa83c8cd217e4973fd4738c57e2f694bd2`，MIT；netstandard2.0，核心无外部包 | 26个核心源码与LICENSE缓存于`Library/NavigationReview/RoyTAStar`，六项.NET静态路径测试通过；未接入Unity。当前优先小样候选，非完整战斗导航系统；动态占位、不同体型与动作需另行处理 |
| https://github.com/ikpil/DotRecast | `6fce4ac0d59f4d4efdf9de0a9e5beae5784bca12`，Zlib；当前netstandard2.1 Core依赖Unsafe6.1.2 | 只读检查模块和csproj，未导入/编译；功能更完整但当前小平面接入成本较高 |
| https://github.com/juhgiyo/EpPathFinding.cs | `e0d3d4bf735364774912df7f5c3b44f8bec0457a`，README含MIT文本；旧.NET4.0/C5依赖需核查 | 只读源码目录/工程/README检查，未编译，不优先 |
| https://arongranberg.com/astar/documentation/stable/getstartedgrid.html 及 https://arongranberg.com/astar/docs/localavoidance.html | 官方产品文档；Local Avoidance为RVO/ORCA且属Pro功能，不能把产品免费版当成MIT开源库 | 未下载、购买或接入；可作为成熟集成候选，具体版本、许可与Unity兼容需单独实测 |
| https://docs.unity3d.com/Packages/com.unity.ai.navigation@1.1/manual/NavInnerWorkings.html | Unity官方AI Navigation1.1文档；NavMesh是空间表达，内部A*搜索、局部RVO避障 | 当前工程尚无AI Navigation/modules.ai依赖，未接入；成熟集成备选，须解决与纯规则固定步长的适配 |

完整审查、提交时间、依赖差异及推荐边界见`Reports/Combat/navigation-options-20261125.json`，Roy隔离测试见`Reports/Combat/navigation-roy-probe-20261125.json`。本轮未修改运行时或重打APK。

2026-11-25 补充官方产品信息核查：Aron Granberg [下载页](https://arongranberg.com/astar/download)当前列出 Free4.2.17（2021-11-06，声明兼容Unity2019.3+）及Pro5.4.7（声明兼容Unity2022.3+）；[官方FAQ](https://arongranberg.com/astar/documentation/stable/faq.html)允许Free用于商业项目，[购买页](https://arongranberg.com/astar/buy/)说明Pro采用Asset Store许可。仅核查声明，未下载包、未购买，也未验证本工程兼容。EpPathFinding固定提交的csproj已确认引用C5 2.4系列与.NET4.0。用户最新允许RVO，候选不因采用RVO而排除。


2026-11-25 本轮落地更新：用户要求继续推进，Roy-T.AStar固定提交的26个核心C#文件已迁入`Assets/LittleGame/ThirdParty/RoyTAStar`，以`LittleGame.RoyTAStar.asmdef`供纯规则Domain引用。修改仅增加动态通行边过滤接口；LICENSE.txt、SOURCE.json保留来源，发行随包许可副本位于`Assets/StreamingAssets/ThirdPartyNotices/RoyTAStar.txt`。未引入其他候选、未付费、未修改外部旧工程。规则层导航场景已通过；Unity正常远征正在验收，手机未验证。后续最终状态读取`Reports/Combat/astar-navigation-20261125/`。

## 2026-11-25 Demo 框架和3D技能接续

既有 Demo 来源此次用于完整 TimelineEditor/MCP Host、共享 UnitCore、3D Animator、AOT/资源热更、服务管理器、UGUI 与构建能力迁移，源工程只读。模型生成物新增 `Assets/Package_Unit/Low/Base/{Role}/{Role}.prefab`，标准技能与 VFX 使用 Package_Unit / Package_Effect；旧 Resources 时间轴镜像归档。没有新增外部素材购买或来源授权。许可沿用既有来源及嵌入包许可，验证状态和限制见 `Framework-Migration.md`。

## 2026-11-26 竖屏技能调校

继续使用既有授权的 PELibDemo/Hovl Studio 本地提取资源，来源工程未改动。当前工程保留的18份源Prefab含粒子，旧40份生成Prefab却只有Transform层级；已修复生成器并重新生成 `Assets/Package_Effect/Low/Base`，逐项核对粒子数量，不再以文件生成成功代替效果验收。缺失原Shader时从序列化属性恢复贴图，适配URP材质并保留生成资产GUID；仅拖尾材质槽按实际启用状态验证。

本项目新增程序生成的刀光弧面、雷击折线、冰晶与集火标记网格粒子（`SkillEffectAccentBuilder`、`SkillEffectAssetBuilder`），用于竖屏可读的主形状；Hovl粒子作为其他效果及辅助层，不新增外部来源或费用。40个运行时Prefab统一由Package_Effect提供；旧Resources副本不作为调效目标。当前逐技能修改、画面、双阵营/画质与实际战斗验证分别见 `Reports/Skills/20261126`，不据此宣称手机效果或性能通过。


### 2026-11-27 真机验收补记

外观与模型的 UnitPackage 路径、AOT 描边 Feature 已在 Samsung SM-G9550 / Android 7.0 实际安装运行。普通怪物在第5波战斗中显示，中文界面、技能和伤害数字可见；触屏部署与冷启动恢复通过，实战与重启日志无 Unity Error 或原生 CRASH。启动黑屏另包含完整规则诊断快照导致的原生崩溃，手机改用精简标量诊断。证据见 Reports/Mobile/black-screen-20261127/validation.json。未据此验收首领真机表现、所有技能或全部机型。


## 2026-11-27 KayKit 地图与多种族英雄方向

- 用户指定收藏室 KayKit 作为地图和英雄来源，并明确 Adventurers、Skeletons 均可作我方英雄，按种族/职业重新考虑整体角色设定。本次是分析建议，未执行角色替换、地图重做或玩法修改。此前优先 TinyHero 的选型结论在新的我方方向上已更新；敌方怪物基线本次未取消。
- 来源入口：`E:/Art/material-vault/libraries/kaykit`；只读检查 `downloads` 原包和 `source/download-receipts.json`，不修改收藏室。Adventurers 官方 https://kaylousberg.itch.io/kaykit-adventurers ，Skeletons 官方 https://kaylousberg.itch.io/kaykit-skeletons ，通用动画 https://kaylousberg.itch.io/kaykit-character-animations 。
- 已获取 `adventurers-free-2.0.zip`：人物 FBX 为 Knight、Barbarian、Mage、Ranger、Rogue、Rogue_Hooded；后两者是盗贼外观版本，不算两个独立职业。`skeletons-free-1.1.zip`：Skeleton_Mage、Skeleton_Minion、Skeleton_Rogue、Skeleton_Warrior。附武器/盾/弩/法杖等；有 `character-animations-free-1.1.zip`。原包回执记录 CC0 与包内许可。EXTRA 的工程师、德鲁伊、大野蛮人、骷髅巨像、死灵法师不在本地免费包内，未购买。
- 地图缓存包括 `dungeon-remastered-github-1.0.zip`、`forest-nature-free.zip`、`medieval-hexagon-github-1.0.zip`。Dungeon 回执固定提交 `b0ca9bd96a8072ab36a3a5464f00ed1e06a16d07`，为官方 GitHub 1.0 Godot 分发（GLB/OBJ），不能当成 itch.io 1.1 的 Unity FBX 分发。Medieval Hexagon 回执固定提交 `84fa4e91af6a88989be7c99e0891cede11f2ca38`。原始入口 https://github.com/KayKit-Game-Assets/KayKit-Dungeon-Remastered-1.0 、https://kaylousberg.itch.io/kaykit-medieval-hexagon 、https://kaylousberg.itch.io/kaykit-forest 。
- 2026-11-27 官方页面核对：Dungeon Remastered 页面重定向为 https://kaylousberg.itch.io/kaykit-dungeon-pack ，页面说明 Remastered 1.1 更名为 Dungeon Pack 1.1；森林免费版不含 EXTRA 的模块地形。已有石地/墙/门与森林摆件可优先组成遗迹林道；六边形适合作地面或远景模块，不要求改变自由布阵规则。
- 建议先做两族（人类/亡灵）、四职业（守卫/战士/射手/法师）、八英雄的交叉阵容。该方案及独立英雄ID合成、羁绊计数、转盘中奖后选英雄都只是设计建议，未覆盖当前四职业、同职业合成和二星分支基线。
- 技术风险与验证：需要重新核对 Unity URP14 材质、人物骨架与通用战斗动作、武器挂点、投射物时序、亡灵细骨在固定竖屏正交镜头的辨识、场景遮挡与手机开销。此次仅原包清单/来源检查与官方页面阅读；未验证新阵容的 Unity/真机效果。未修改运行代码和 MCP 接口；若实施，将同步英雄ID、种族/职业、羁绊、合成预览及正常输入验收。

### KayKit 接入与首关验收

- 首批模型使用同一收藏室的 Adventurers 2.0 和 Skeletons 1.1 免费包。保留无帽 Rogue，持弩小兵使用 Skeleton_Minion 加同包的 Skeleton_Crossbow。通用动作来自 Character Animations Free 1.1 的 Medium 骨架。提取工具为 `Tools/Preparation/import_kaykit_heroes.py`，源包保持只读。
- 八个英雄已由 Unity 生成 UnitPackage 模型和外观，继续采用 Roco 角色材质。生成记录 `Reports/Art/kaykit-hero-build.txt` 包含骨架、动作绑定、挂点和网格数据。首关沿用已接入的普通怪物与石甲巨像。
- 遗迹道路接入 Dungeon Remastered GitHub 1.0 的 OBJ 石门、残墙与装饰柱，以及 Forest Nature Free 的 FBX 树和纹理。保存来源许可，复用现有道路布局和正交跟随机位。
- 刺客图标取自已授权的 PELibDemo Fantasy RPG UI 的 `Component/Icon_PictoIcons_(Original)/btn_icon_dagger.png`，原图及导入记录见 `Tools/Preparation/import_combat_ui.py` 与 `Reports/Art/ui-source-migration.json`。
- Unity 编辑器正常招募和十波回放见 `Reports/Combat/hero-rework-20261127/final`，包含真实模型、Boss 波、蓝条、拖放和 Console 记录。手机表现和性能仍待真机验收。

### 2026-11-27 英雄头像实模快照

- 按用户指定方式，从八名已接入的 UnitPackage 英雄预制体拍摄，保留原模型与材质。统一略俯视三分之四头肩构图，768×768 离屏渲染后缩为 256×256，并导入为 Sprite。
- 单张输出为 Assets/Package_Unit/Portrait/Base/<英雄ID>.png，总览为 Reports/Art/HeroPortraits/hero-portraits.png。上排依次为骑士、游侠、法师、盗贼，下排为骷髅战士、持弩骷髅小兵、骷髅法师、骷髅盗贼。
- 复拍菜单 Little Game/Art/Capture Hero Portraits，代码 HeroPortraitCapture.cs。已修正首轮法师全身取景和帽盔贴边问题，八张完成总览目视检查，Console Error 为零。尚未接入战斗 HUD，手机小尺寸效果待验收。本次仅新增美术资产和编辑器工具，玩法与 MCP 协议无需变更。

### 2026-11-27 战斗 HUD 资源落地

- 沿用已授权的 PELibDemo GUI PRO Kit - Fantasy RPG 的面板、卡片、按钮和职业图标。新增同套件 PictoIcons 的 human、skull、user_1 图标用于种族、首领和人口，具体来源、目标路径、哈希登记在 Reports/Art/ui-source-migration.json，外部资源工程保持只读。
- 伤害榜和候补卡片使用本项目实模快照 Portrait 资源，统一由 UnitPackage 加载，地址 Portrait/<英雄ID>。没有新增热更脚本 Resources 镜像。
- 布局与统计验收记录位于 Reports/Combat/hud-rework-20261127，手机状态以该报告为准。



### 2026-11-27 Demo 对象池与关卡预热复核

- 既有授权来源 F:/Git/kabu_mobile/demo/client-demo/Assets/Scripts/HotUpdate_Main/Mgr/Pool，本次只读比对。现有 PoolMgr/PoolGroup/OnePool 已迁入同源实现，战斗模型和特效沿用该池。
- 本工程新增每地址至少一只休眠实例的 Prewarm、创建/复用计数；按本关全部波次怪物与招募池英雄的普攻和技能绑定收集模型、特效。特效统一使用 EffectPackage，场景退出释放；未修改外部源工程。
- 验证记录：Reports/Performance/20261127，Unity Editor 结果不代表手机或 HybridCLR 验证。


### 2026-11-27 导航性能与 Burst/Jobs 只读技术依据

- Unity 2022.3 Job System 官方： https://docs.unity3d.com/2022.3/Documentation/Manual/JobSystemNativeContainer.html 、 https://docs.unity3d.com/cn/2022.3/Manual/JobSystemCreatingJobs.html 。研究数据布局、线程读写依赖和 Schedule/Complete 时机，未据此宣称已接入多线程导航。
- Unity Burst 类型支持： https://docs.unity3d.com/Packages/com.unity.burst@1.8/manual/csharp-type-support.html 。工程现有嵌入包版本1.8.21；现有导航的托管对象图、字典和委托未被Burst编译。
- HybridCLR 官方 DOTS： https://www.hybridclr.cn/docs/basic/dots 。普通版本热更部分Burst代码以解释方式运行，后续若采用原生Burst计算内核，拟放AOT程序集，热更规则经数据接口调用；本轮仅研究，未购买或接入新版本。
- 现有Roy-T.AStar来源和MIT许可不变；本轮对同一占位快照复用边检查和穷尽搜索可达集，修复最小堆删除内部节点后堆序错误，修改说明写入Assets/LittleGame/ThirdParty/RoyTAStar/SOURCE.json。


## 2026-11-27 导航系统重新选型的新增只读来源

用户要求结合实际需求、网络和GitHub重新选型，不再继续累加局部补丁。来源审查及固定提交保存于 Reports/Combat/navigation-review-20261127/source-audit.json；本轮未安装候选或迁入新运行时代码，研究不等于素材或第三方整体许可授权。

- Unity AI Navigation1.1官方：NavInnerWorkings、AboutObstacles、MixingComponents，链接见该目录README。适用Unity2022系列的原生导航原理、RVO、切洞与组件组合。原生NavMeshAgent是研究首选候选，尚未进行本项目横向实测。
- https://github.com/snape/RVO2-CS ：Apache-2.0，当前固定5cc83e25da523ef21963f6e925920f2d3eef82fb，csproj目标net10.0，不能直接断言Unity2022兼容；只读源码/依赖审查。
- https://github.com/Nebukam/com.nebukam.orca ：固定703ec434f4a5a56863991c8954015c3a3150ec37，Burst/Jobs ORCA，Unity2022.1包，附加依赖较多；LICENSE.md为空、API为NOASSERTION，未核实可直接采用，不标成MIT已授权。
- https://github.com/sarkahn/pathfinding ：固定8d306163e6b8fe94dce21df4b0fcf7d6e2f2a087，MIT、2020年最后提交，Burst/Jobs路径内核参考，不包含完整人群/战斗站位。
- https://github.com/innocentmiau/MiHordeTraffic ：固定17ba7e847f147e40b2c9351a314b07a645732bb4，MIT，Unity6000.3与Collections2.6.8等依赖不匹配当前工程；仅研究流场分层，不迁包/升级工程，作者五千单位数字不是本项目性能。
- https://gamma-web.iacs.umd.edu/ORCA/ ：作者研究说明，用于区分局部速度避障和全局寻路；页面旧软件下载条件不替代具体GitHub版本的许可证。
- 既有 https://github.com/ikpil/DotRecast 本次复核固定6fce4ac0d59f4d4efdf9de0a9e5beae5784bca12，Zlib、netstandard2.1等目标；尚未接入，当前不优先再引入一套C# Recast/Detour栈。

### 2026-11-30 本工程角色编辑器接入

- Unity 菜单 Little Game/角色编辑器，首版提供绑点页，默认选中 Knight。打开角色预制体后，可重新指定绑定目标、自动补齐骨骼绑定、在父骨骼下创建点、编辑局部位置与旋转，并在 Scene 中定位和调整。支持 Unity Undo。解除仅移除绑定，保留节点对象，标准节点缺失时沿用运行时自动补齐行为。
- 使用窗口内「保存角色与绑点」保存预制体和同目录 _Node_Data.json。JSON 保留路径与编辑变换，UnitAssetBuilder 重建资源时恢复。父骨骼缺失时重建报错。Unity 自带保存仅写预制体，重建恢复记录需通过窗口按钮更新。
- 技能预览读取兼容 JSON 路径映射，实战沿用预制体 UnitMono。玩法命令和 MCP 协议无需变更，现有菜单工具可打开窗口与执行 Little Game/Combat/Verify Character Bindings。
- Unity 2022.3.62f3c1 编译通过，临时 Knight 样本的预制体保存回读、新建点重建恢复、技能预览 JSON 兼容检查通过，临时资源已清理。Console Error 为零，已有技能编辑器 AnimatorController 警告仍存在。本次未调整正式角色点位，未构建手机包。完整鼠标拖动交互仍待进一步检查。


### 2026-11-30 角色绑点实际校准与 MCP 更新

已实现 `little-game.character-editor` MCP 扩展，并通过共用编辑入口校准 Ranger、Knight、Mage、Skeleton_Minion 的七类标准绑点，保存至现有 UnitPackage 预制体和同目录恢复 JSON。本条更新此前“未调整正式角色点位”的验证范围。来源仍为已登记的 KayKit 模型与动作。四名角色均采样待机、攻击和行走，正常招募骑士、骷髅弩手、法师完成第一波，Console Error 为零。详情、标注图及现有武器缺失/持握方向边界见 `Reports/Art/CharacterBindings/20261130/README.md`。


### 2026-11-30 全部角色绑点校准

现有 UnitPackage/Low/Base 共 17 个角色预制体已逐个校准，共 119 个标准绑定。八名 KayKit 首批英雄、Cute Monsters 的 Grunt/Runner/Armored/Healer、AutoClash Giant 以及既有 PELibDemo 的 Shield/Archer/Storm/Frost 均已保存同目录恢复 JSON。全部源模型来源沿用既有授权登记。

五种怪物按实际骨架定位，疾行狼前爪与嘴部、寄居蟹双钳、巨像双拳、飞行妖精悬浮骨架均分别处理。MCP 1.1.0 支持角色空间定位。全量恢复和 120 次动作/视角采样检查通过，Unity 正常十波 Won，五种怪物全部出场，Console Error 为零。逐角色图示、正常玩法覆盖范围和既有武器缺失/方向边界见 `Reports/Art/CharacterBindings/20261130/ALL-README.md`。


### 2026-11-30 技能编辑器横屏取景技术依据

只读查阅 Unity 2022.3 官方 SkinnedMeshRenderer.BakeMesh API，https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SkinnedMeshRenderer.BakeMesh.html 。用于当前姿势蒙皮几何取景与缩放坐标核对，未引入外部代码或素材。实际取景以项目截图和近距/远距/巨像验证为准，详见 `Reports/Skills/20261130/camera-framing.md`。

## 2026-11-30 基准弹体轮廓

本工程自产网格与粒子配置，用于 `fx_arrow_basic`、`fx_lightning_orb`、`fx_ice_shard` 的可读轮廓。生成器 `Assets/LittleGame/Client/Editor/ProjectilePresentationBuilder.cs`，网格/材质位于 `Assets/LittleGame/Art/SkillEffectsGenerated`，输出仍使用已有 Package_Effect 预制体地址。没有新增外部来源或付费依赖。

预制体保留原 Hovl Studio 源视觉子节点但禁用，当前使用明确的箭头、带折线尾迹的雷球及冰晶网格粒子；不在特效预制体挂载业务脚本。Build Skill Effects 会自动保留该生成策略；单独重建菜单为 Little Game/Combat/Rebuild Readable Projectiles。其余技能共享同一特效地址时会读到新轮廓，但本轮仅对三个普攻样本逐项调校尺寸与出手帧，不把其余主动技能写作已逐项验收。

实际验证范围及截图见 `Reports/Skills/20261130/projectiles`；Unity Editor 画面不能作为手机效果或性能结论。

## 2026-11-30 Android 导航引擎模块保留依据

- 来源：Unity 2022.3 官方 https://docs.unity3d.com/cn/2022.3/Manual/unity-linker.html 与 https://docs.unity3d.com/cn/2022.3/Manual/ManagedCodeStripping.html；引擎模块边界补充 https://docs.unity.cn/Manual/managed-code-stripping-content.html 。本次只读查阅，不迁入外部代码、资源或付费依赖。
- 用途：排查 Android 热更 DLL 加载时缺少 UnityEngine.AI.NavMeshData。主包显式引用 AI 类型，并通过项目维护的 link.xml 保留 AIModule 成员；不改生成目录的 HybridCLR link.xml。
- 验证：首次构建安装后复现黑屏，证据位于 Reports/Mobile/20261130-174132；修复后结果与限制见 Reports/Mobile/20261130-build.md。

## 2026-12-01 金币图标简化

- 采用用户已授权 PELibDemo GUI PRO Kit Fantasy RPG 的 `Component/Icon_PictoIcons_(Original)/btn_icon_coin.png`，原始 54×54 透明单枚金币图形，原文件只读，复制为 `Assets/LittleGame/Resources/CombatUI/GoldCoin.png`；运行时使用金色 tint。替换顶部与招募钱包的复杂钱袋，调整安全留白及数字对齐。源路径和 SHA256 见 `Reports/Combat/20261201-gold-wallet/source.json`。


## 2026年12月1日 每类六名与外形匹配补充

用户确认每个种族和职业至少6名，形象必须匹配；升星换外观为可选，也可同模型小幅视觉缩放。用户附图C:/Users/1250c/AppData/Local/Temp/codex-clipboard-05b129d0-f3f0-4796-8b87-efdd7bce1b3d.png对应Toon RTS Elves预览，仅为骑士方向候选，未确认替换现有角色。

既有授权来源新增核查入口为AutoClash/Assets/ModelNew、Assets/Model/BackupModel和PELibDemo/Assets/GameAsset/Prefab/Character。它们多为源模型的游戏装配，不重复计数。ModelNew/BoneGuard.prefab确实存在，补充此前只查Characters目录没有prefab的记录。Zelda/Model/people.jpg已实际查看；其他新本地模型仍需Unity逐个出图。

外部主候选及官方入口：

- Toon RTS Units Elves：https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685 。英文商店查询US$30、v1.2、Unity6000.5。含步兵、枪兵、弓手、法师及骑乘方向，模块化装配不直接等于不同英雄数量。
- Toon RTS Units Orcs：https://assetstore.unity.com/packages/3d/characters/toon-rts-units-orcs-78906 。英文页面US$25、v1.4、Unity6000.5，红袍法杖兽人作为法师候选。以上两包均需核对可得兼容版本，不升级当前工程迁就素材。作者入口：https://polygonblacksmith.wixsite.com/home 。
- Meshtint Pack10：https://www.meshtint.com/products/monsters-ultimate-pack-10-cute-series ，作者US$129.99、Unity2022.3.7起。鱼、鲨鱼、章鱼、龟四家族三阶段仅算四个身份；现代护目镜/炮管等装配需筛选。角色与动作描述用于适配候选，不作为已导入结论。
- Fish Man：https://www.meshtint.com/products/fish-man-cute-series ，US$14.90，持刀形象适合近战；不拿它充射手。Fish Merman具三叉戟投掷动作，可另选同家族的投掷射手外观。不能将两形态算两名角色。
- Shark Pirate Humanoid：https://www.meshtint.com/collections/creatures/products/shark-pirate-humanoid-cute-series ，US$16.90。允许单模型后可固定步行形态，无需强制一星陆上游泳。与Pack10避免重复获取。
- Pack03野兽来源沿用同日上文作者入口与US$121.90页面记录，猫、犬、鼹鼠各计一个家族。商品图的仙人掌和骷髅不计野兽。

上述官方人物预览已实际查看，浏览器截图在Reports/Design/20261201-unit-roster/*-official-preview.png；不是本项目新增角色Unity截图。价格为2026-12-01页面查询值，地区币种可能不同，获取前复核。没有付款、下载外部包或新增授权结论。

其他仅作比较的官方资源：https://infinitypbr.com/packs/low-poly-humans-elves-orcs （当前Unity6+，半兽人不直接当目标兽人）；https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/low-poly-characters-megapack-bundle-animated-308281 （人类/兽人模块化备选）；https://www.meshtint.com/products/monsters-ultimate-pack-09-cute-series 与 https://www.meshtint.com/collections/science-fiction/products/monsters-ultimate-pack-11-cute-pro-series （树人与自然精怪储备，未计精灵）；https://wiki.meshtint.com/ （进化分组参考）。写实高面数兽人、2D或圣诞精灵不纳入本轮候选；没有使用非官方转载下载。

最新设计：Docs/Design/2026-12-01-expanded-unit-roster.md；机器清单：Reports/Design/20261201-unit-roster/expanded-roster.json。43个设计候选中28个定位本地模型、15个外部选型候选；稻草人、花仙、植物不再默认归精灵，仍为储备。未全部通过外观/动作验收，未修改运行CSV、新增模型接入或构建手机。


## 2026年12月1日 四套角色包已提供

用户提供E:/Art/plugins并要求开始接入分析，明确使用本项目Shader匹配当前管线。实际包为Toon RTS Units - Elves 1.1.unitypackage、Toon RTS Units - Orcs 1.3.1.unitypackage、子目录内Monsters Ultimate Pack 03 Cute Series v1.0.unitypackage和Monsters Ultimate Pack 10 Cute Pro Series1.0.unitypackage。获取状态由外部待提供改为本地源包已到；授权按本次用户提供用于本项目处理，原始包只读不修改。

已顺序读取四包完整归档并记录SHA256、路径、材质属性与Rig meta：Reports/Design/20261201-unit-roster/downloaded-package-inventory.json。包内pathname附带换行00，分析器只取首行；后续提取需规范化并限制输出路径，不能直接使用原始pathname。四包未发现C#脚本，Prefab与动作/配件/配色仍须去重。

角色使用既有Roco/Character、URP14.0.12、Linear和UnitToonOutline；Standard贴图、PBR Mask、表情与透明部件需要逐材质映射。素材内混有Humanoid、Generic等，不能沿用当前导入器无条件Generic转换。Pack10章鱼Face与海龟眼镜等存在特殊/透明材质，当前Roco主体为Opaque，须按实际试样决定最小兼容扩展。计划见Docs/Design/2026-12-01-unit-import-and-render-plan.md。

本轮仅静态分析与计划，未导入角色、修改Shader或运行配表、构建手机。下载包版本不同于此前官网最新Unity6版本，不能直接套用之前的版本风险结论；仍需实际Unity导入核验。


## 2026年12月1日 角色试样与Demo Cutout实查

本条更新上文仅静态分析的状态：四个已授权用户提供包已提取105个依赖资产，生成七个隔离角色试样，不包含源演示场景和第三方脚本。原包保持只读；来源、GUID重映射、源与导入哈希见Reports/Design/20261201-unit-roster/trial-source-manifest.json与unity/imported-files.json。当前试样共8个转换材质，逐槽保留贴图、颜色和UV，保留原Humanoid/Generic导入类型，1024贴图上限。

只读核对F:/Git/kabu_mobile/demo/client-demo-assets/Assets/Art/Shaders/Scene/Cutout.shader，实际Shader名Scene/Cutout；Roco共享注释提到Cutout，但本次该美术工程Assets未发现独立角色Cutout实现。已有Demo渲染授权适用，本项目据其透明裁切机制并复用本项目Roco光照增加Roco/CharacterCutout，不迁入场景Shader替换角色主体。源文件哈希见unity/demo-cutout-sources.json。四个渲染Pass同步裁切，17项Editor GPU像素检查通过；半透明玻璃与粒子仍需单独适配。

实际Unity结果与取舍见Docs/Design/2026-12-01-character-render-trials.md。七个试样21张动作采样、骑士对照、正常第一波回归已完成，尚无新增角色正常招募、完整技能或手机验证。精灵重甲/骑乘仍为候选，不自动替换赤蔷骑士。


## 2026年12月1日 升星外观与候选实图扩充

继续使用已登记四个用户提供包，未新增购买或网络下载。隔离试样现22个形态，覆盖原15个新包候选及升星、替补对照；22形态不按22名计数。实际358MiB左右的359个依赖资产与meta共718文件，18个转换材质，最新来源与哈希仍在trial-source-manifest.json及unity/imported-files.json。新包66张动作采样，另外复拍已授权RPGTinyHeroWavePBR生成的Package_Unit/Low/Base/Archer作为H10人类射手替补，其源MC11/Body08/Hat05与既有KayKit Ranger不同；并未作为新招募身份接入。

战犬DogPup/DogBark/DogBowwow、掘地兽Burrow/MoleRat/MoleRatKing各按一个家族审阅星级。木精灵步行与骑射建议同一身份升星，尚未确认合并；高等精灵头盔弓手E08保留次选，不把仅头部变化直接视为已验收独立角色。TitanTurtle即使去掉枪仍有明显科技装甲，本轮不推荐为奇幻海龟升星，普通Turtle仍可同模型使用。源包部件没有删除或修改。

具体身份、种族职业计数条件、实图和未完成项见Docs/Design/2026-12-01-star-appearance-and-roster-review.md及expanded-roster.json/star-appearance-review.json。MCP调用共用试样菜单，Unity编译成功，Console四类均0；不是完整动作、实战技能、手机渲染或性能验收。原角色商店与属性技能配表未修改。

用户关于升星感受的附图C:/Users/1250c/AppData/Local/Temp/codex-clipboard-58a81179-292b-42f1-aa96-ea71373a5496.png为本项目上一轮骑士渲染的局部参考，已原样归档Docs/Design/References/knight-star-user-reference.png；来源与SHA256见unity/expanded-review-validation.json。不是新增独立模型或第三方资产来源。

## 2026-12-01 原28席本地候选隔离审阅补充

沿用已授权AutoClash与PELibDemo，未新增外部来源，原工程只读。源模型、共用动作及依赖754项约539.5MiB位于Assets/LittleGame/Art/LocalRosterSources/20261201，源与目标SHA256及失效GUID见Reports/Design/20261201-unit-roster/local-source-manifest.json。新GUID隔离、保留Rig、剥离源业务MonoBehaviour；Roco审阅资产位于LocalRosterTrials，不注册正常角色。

27席有可见模型，B03蝙蝠源网格/Avatar/动作引用失效。O02改拍同目录身体FBX与orc_mat，U08改拍同源SpecterMesh与PolyartDefault，原Prefab未修复。H05/H06/H07/H09暂用原Zelda/Mapping/PolyArtTex.TGA补嵌入材质缺失，映射未定案；H05～H09动作轴向未通过；U05仍为静态AnimatedMesh网格。S02三头蛇海族依据不足，O01/O03独立身份有重复风险。108张图含参考姿态及动作槽，不等于动作验收通过。详见Docs/Design/2026-12-01-local-roster-visual-review.md，未改运行玩法或构建手机。

## 2026-12-01 角色补位与42席条件优化

沿用原授权来源，没有采购或新网络来源。新包Pack03 Skeleton Mage、新兽人包ORC_Heavy_Infantry/ORC_Light_Infantry只读提取，补充清单Reports/Design/20261201-unit-roster/supplement-package-manifest.json共27项（含既有依赖复用），源版本仍Pack03 v1.0及Orcs1.3.1。另从AutoClash/Assets/Assets/Spider King Cute Series提取20项约14.6MiB到RosterSupplementSources/20261201，独立GUID、原Rig、去源业务脚本，无未解析GUID；清单supplement-local-manifest.json。Roco隔离采样图为新包3形态9张，蜘蛛4张参考/动作，未接正常商店、Timeline或实战。

B07蜘蛛王建议野兽/刺客、U09角冠骨咒师建议亡灵/术士、O07斧盾重装建议兽人/骑士，名称/归属均未确认。兽人轻装和重装只作O07同身份可选装束，不各算一名。原43席、两个旧储备和旧条件方案保留；另有42席优化提案，具体人数与风险见Docs/Design/2026-12-01-roster-optimization-proposal.md。新增fly/crawl名称识别属于编辑器采样，不新增空军或爬行实战规则。初次fly识别异常留档，修正后重跑；最终Console及编译以roster-optimization-validation.json为准，不能外推手机或完整动画验收。

## 2026-12-01 KayKit既有人类原配装备修复

沿用已授权收藏室KayKit adventurers-free-2.0.zip（E:/Art/material-vault/libraries/kaykit/downloads），只读提取原Assets/fbx(unity)/的sword_1handed、shield_badge_color、bow_withString、staff、dagger五件FBX到UnitSources/KayKit/Equipment。来源入口、文件SHA256与原包SHA256见Reports/Design/20261201-unit-equipment/source-manifest.json；没有使用EXTRA/SOURCE内容或新增网络来源。

按作者handslot.l/r给现有Knight/Ranger/Mage/Rogue补剑盾、弓、杖、匕首，复用各角色现有Roco材质；直接修UnitPackage四个Prefab，生成器同步。未改角色Rig、动作或绑点JSON。Ranger武器令整体包围盒增高4.9%，运行身体归一化排除Equipped_装备；MCP四人实测身体高度仍1.18。24张前后动作对照，正常购买/部署及前三波自然通过，有游侠箭矢命中；仅Editor，不是手机或完整技能/星级验收。MCP3.4.1/schema9兼容增加装备与归一缩放观察字段。详见Docs/Design/2026-12-01-human-equipment-repair.md；候选H05～H09等装配问题仍保留，未确认42席身份或新羁绊。

## 2026-12-01 Zelda五名人类候选隔离修复

沿用已授权AutoClash的Assets/Assets/Zelda，未新增外部来源，原模型/动画/武器/色板及提取副本均保持只读。20项实际使用资产的源/目标哈希核查见Reports/Design/20261201-zelda-candidates/source-validation.json；此前138份运行配表/绑点JSON/动画也未变。源五模型为Generic/NoAvatar，旧动作预览重复−90°轴向；仅派生ZeldaCandidateTrials撤去外层重复轴向并生成Generic Avatar，源Importer不改。

原包Sword01/02、Shield01/02、Axe01、Wand01/02接动作控制节点；只在试样剔除UCX/UBX碰撞代理渲染，盾校准局部X90°。H08按Ally色板，其余按PolyArt；H05/H09可选FaceReadable仅拆面部三角形材质槽并从同源色板取暖棕格，源色板、顶点、UV、权重、bindpose、索引集合不改，原深棕版本保留。这是可读性提案，非作者原色修复或用户已选肤色。五人各有3类动作图，另Walk/Attack起始0.6s连续Animator.Update共70检查/40帧，非完整动作/技能/逐星级/实战验收。详见Docs/Design/2026-12-01-zelda-candidate-repair.md；未改运行商店或构建手机。

## 2026-12-02 赤蔷骑士盾锋派生动作

复用项目已授权KayKit Character Animations的UnitSources/KayKit/Animation/Rig_Medium_CombatMelee.fbx内Melee_Block_Attack，仅派生Knight_ShieldStrike.anim为非循环、清源事件；源FBX/Importer不改，没有新增外部下载或付费内容。现有Knight控制器及生成器增加ShieldStrike状态，沿用Roco/Character与既有剑盾装备。专用技能时间轴、运行验证和边界见Docs/Design/2026-12-02-knight-skill-calibration.md；不将此验证扩大为全部候选角色或逐星级通过。


## 2026-12-02 骨盾卫士原目录骨架恢复

继续使用既有授权AutoClash源，未新增采购或下载。准确路径为 `E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/003_Undead_BoneGuard/003_Undead_BoneGuard_1.FBX`，原Generic Avatar有效，含Idle/walk/Attack/Die/Run/Spawn与独立剑盾；本轮隔离复制FBX及原Importer设置，仅更换GUID，源只读。其UV可正确使用既有Texture_Character_Ally色板及Roco/Character，替代此前错用缺BITGEM贴图的skeleton_swordsman_animated源。源/复制SHA256一致；既有静态BoneGuard_2模型与新骨架试样分别保留，不自动宣称全部星级或技能验收通过。来源核查、模型恢复及挂点证据：Reports/Skills/20261202-roster-sockets。
