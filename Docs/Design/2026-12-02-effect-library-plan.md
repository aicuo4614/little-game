# 2026-12-02 面向技能编辑器的特效库设计与选型复核

## 当前结论与范围

用户进一步明确：资源库是为了帮助助手可靠地使用技能编辑器做好技能；每个效果需要特点描述和使用规则，插件以质量和适配优先，允许购买。长期规则已写入 `skill-effect-library-rules.md`。本轮是源码检查、架构设计与商品页复核，没有创建Unity库窗口或新MCP接口，没有导入插件、替换效果、购买或构建手机。

建议采用“外部原包归档＋当前Unity内预览库＋独立运行副本＋可检索资料卡”。它让角色、场景、URP14、Linear、Bloom和实际战斗镜头参与筛选。若大包引发GUID、编译或导入问题，先用独立Unity2022.3/URP14试验工程检查，再把选中内容迁入当前作者库。独立工程不是日常编辑技能的唯一入口。

## 已核对的现有接入点

- 项目Unity2022.3.62f3c1、URP14.0.12；当前效果生成器40个EffectId引用18个源Prefab，外部Hovl源库219个Prefab文件，含重复模式和变体。清单沿用 `Reports/Art/20261202-vfx-expansion/inventory.json`。
- `TimelineClipPlayEffect.cs` 提供逻辑名与Prefab选择，使用标准单位挂点、偏移及共享播放器；粒子与Animator有时间采样逻辑，支持AffectedByHitStop。
- `TimelineClipPlayBulletConfig` 已有起终点、移动延迟、速度、弹道类型、朝向、弧高和缩放关键帧；`TimelineClipPlayHitConfig` 有特效逻辑名、挂点、命中通知与HitStop语义。
- `EditorTimelineAssetPathUtil` 只按Package_Effect逻辑名解析运行特效，Low/HQ与Base/OnDemand有既定解析顺序。不能把一个Editor库Prefab路径直接写进EffectPath就宣称可运行。
- 现有MCP `assets` 只按资源类型/路径文字搜索并返回path/address；默认只查Package_*。没有视觉语义、动态证据、资料卡和已测参数，也没有本方案后述的专用特效库接口。
- `Assets/AssetBundleCollectorSetting.asset` 的EffectPackage以CollectAll采集 `Assets/Package_Effect`；运行副本放进去就可能被打包。目录在直接采集范围之外也可能因传递依赖被带入，必须检查依赖闭包。

## 建议的布局（待实施）

| 内容 | 建议位置 | 用法 |
| --- | --- | --- |
| 原下载包、许可和版本 | `E:/Art/material-vault/libraries/combat-vfx/` | 只读归档，不直接被运行依赖 |
| 可移植索引、资料卡、验证证据 | 项目 `ArtLibrary/Effects/`，大媒体可置外部库 | JSON主数据＋Markdown说明/索引；项目相对媒体路径或外部root别名，不在共享索引中写死机器绝对路径 |
| 当前Unity内作者库 | `Assets/Editor/EffectLibrary/` | 导入经过隔离的源/预览副本与必要依赖，供独立库窗口预览；不放Package_*/Resources/StreamingAssets |
| 当前项目已选运行副本 | `Assets/Package_Effect/Low/Base`等既定目录 | 延续实际逻辑名和EffectPackage加载；拥有独立适配依赖，不能反向引用Editor作者库 |

上述新目录尚未创建和迁入内容。资料卡索引为事实主源，说明页和界面读取同一份数据，避免中英文名称、参数和检索结果分叉。EffectId与源GUID分开；素材版本更新、移动目录或生成运行副本都不应导致一个效果失去历史。源包GUID冲突时进行依赖闭包级映射并记录，不能只改Prefab GUID却留下断引用。

## 资料卡应回答的实际问题

需要能回答：“找一个适合1.18高骑士的短促前向横斩，右手出手，能受HitStop影响，残留短，不遮住敌人”。检索结果应返回效果形状、适用阶段、证据图/视频、已测方向修正和尺度、兼容状态、运行逻辑名与推荐轨道。本文没有据此批准任何角色技能设计。

每项字段定义见长期规则。扫描阶段只记录源身份、文件、GUID、依赖、粒子与材质等技术信息；不能由Flower slash等文件名自动编造视觉描述。观察阶段在同一光照下完成近景、战斗远景和暗亮背景对照，记录真实时间戳。粒子duration、最长startLifetime和肉眼消散时间必须分开，带子发射器/拖尾时用实际采样确认。有限循环效果与无限循环效果使用不同停止测试，不计算一个假的统一“时长”。

方向、形状、时序、编辑器可采样性和成本是选型核心。按视觉家族归并变体，但每个颜色、循环、发射方式保留独立身份与差异；同名不强行合并。每份测量附相机、分辨率、世界尺度、随机种子、播放速度、Bloom和平台等条件。

## Unity窗口与AI接口（待实施）

库窗口建议包含：主题/形状/阶段/验证状态筛选、动态缩略预览、描述与限制、参数与依赖、当前角色对照，以及“在当前播放头试用”操作。详情必须提示原始素材与适配副本的差异。尚未准备运行副本时只能库内预览，不向正式Timeline写一个不能解析的地址。

AI与人工使用同一索引。建议增加检索、详情、生成预览、准备运行副本和列引用等操作；具体命令名称待实现后登记到真实MCP Catalog，不在当前调用中假装存在。查询返回分页total、catalog版本/指纹、稳定EffectId、关键参数及证据路径，避免把整库大图全部塞入上下文。编辑操作继续遵循当前revision与未保存缓冲保护。

接入顺序：检索候选→查看多帧/动态证据→在真实角色与时间轴上试用→记录所需适配→生成独立运行副本并确认逻辑名可解析→通过现有编辑器写轨道→检查方向、两阵营、HitStop、拖动采样、重播、停止、池化→实战与手机分别记录。循环状态由状态起止控制停止和拖尾，不让预览循环偷偷变成永久运行实例。

## 插件复核：质量、适配与用途优先

2026-12-02重新打开官方商品页。当前浏览器显示未税价，与前一轮含税地区显示不同；应以用户登录后的价格、权益和可下载版本为准。以下是采购候选与条件，不是已经购买、许可确认或本工程验收。当前技术门槛是Unity2022/URP14与编辑器的粒子/Animator采样，不只看宣传视频。

| 候选 | 本轮页面事实 | 对本项目的判断 |
| --- | --- | --- |
| [Sword slashes PRO](https://assetstore.unity.com/packages/vfx/particles/sword-slashes-pro-173450) | $20；22种斩击＋11连招；列2022.3.12、URP、移动平台；独立斩击并非武器轨迹系统 | 第一优先专项候选；需要检查实际形状、角度、规模和拖动采样，不认为一套包自动完成近战 |
| [Epic Toon VFX 4 - Fire and Water effects](https://assetstore.unity.com/packages/vfx/particles/epic-toon-vfx-4-fire-and-water-effects-279952) | 上轮已核对12种水火、2022.3.12与URP；含税价$25.30，本轮未重新报价 | 海族/水火专项候选；先看效果能否形成水流/冲击的形状，不能只因标题有Water就认定全海族覆盖 |
| [Black mage spells](https://assetstore.unity.com/packages/vfx/particles/spells/black-mage-spells-197825) | $30；10种＋后增4种、音效图标；列2022.3.12/URP，提供Mobile quality演示 | 亡灵/暗系候选。页面定位偏写实，必须核对我们的卡通角色、缩小镜头、透明覆盖和暗背景辨识；暂不认定适合全亡灵 |
| [White mage spells](https://assetstore.unity.com/packages/vfx/particles/spells/white-mage-spells-161173) | $39；10种法术、26效果Prefab、音效图标；列2022.3.12/URP，提供Mobile quality演示 | 高辨识治疗/圣光表现需要升级时再评估；与已有Heal/Buff/Shield先比较，避免重复。页面同样偏写实 |
| [RPG VFX Bundle](https://assetstore.unity.com/packages/vfx/particles/spells/rpg-vfx-bundle-133704) | 页面当前v6.1.1，列2022.3.12/URP；$24促销/$48原价；内容跨投射物/法阵/状态/攻击/激光等 | 本地有同名目录和其他相关源，先核对原始账号权益、完整包和版本，不直接重复购买，也不把本地18个同名目录Prefab当当前商店全包 |
| [Cartoon FX Remaster](https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-4010) | 前轮已核对手机、Unity2022、URP及50+基础效果/变体 | 作为卡通通用辅效的另一方向；可用免费选样比风格。若Hovl主风格符合项目就不强行混搭；免费与否不决定质量排名 |
| [Stylized Poison Spells](https://assetstore.unity.com/packages/vfx/particles/spells/stylized-poison-spells-426626) | $39；20种毒酸法术含音效；仅列6000.0.67，原始Unity6 | 主题值得研究，但尚未证实有Unity2022兼容版本，当前不直接推荐下单；URP兼容不等于URP14兼容 |
| [VFX Master Library – Complete 10 Years Collection](https://assetstore.unity.com/packages/vfx/vfx-master-library-complete-10-years-collection-376434) | $650促销/$1300原价；仅列6000.0.67；含多种写实/卡通/科幻系列与既有包，描述称旧购有折抵；完成合集并非承诺包含作者所有未来新包 | 当前不推荐作为本项目第一笔购买。需要可下载的2022版本和实际风格适配证据；大而全不能替代可检索资料卡，也会重复既有内容 |

Hovl列2022的上述付费包仍有“2023以下Support package”商品依赖；本轮支持包显示$4.99，描述同时说明购买权益/版本支持。使用用户实际下载内容核对，不自动采购支持包、不修改项目Unity版本迁就素材。

采购建议：先把已有Hovl作为主资源家族逐项观察；Sword作为近期最明确的付费专项候选，水火作为下一专项，Black mage按真实视觉需求试样。White mage和通用库按缺口选择。毒/蛛网继续找能明确运行于2022的合适素材，不能仅用绿色换色就算主题完成。最终以实景试样的形状、可编排性与性能选“对”的资源，价钱是成本项而非视觉质量证明。

## 分阶段交付与边界

1. 先扫描已有完整219文件及用户新下载的包，建立来源/依赖/家族索引。包未到的条目标记待获取。
2. 按完整42席需求矩阵优先观察近战、水系、毒/亡灵与持续状态，同时保留全库剩余待观察队列；每条选用效果先有资料卡与证据。
3. 做Unity库窗口和同索引查询接口，先以代表性效果验证逻辑名迁入、拖动、重播、HitStop、池化与排包闭包，再扩大批量。
4. 进入逐角色技能：动作和准确出手点先核对，再编排效果，规则与视觉命中同步，正常实战和手机验证分开报告。

本轮已完成规则与实施设计，**尚未完成全库视觉描述、资料卡数据、动态预览、Unity库窗口或检索接口**。没有运行旧角色修复菜单、没有改202挂点、没有触碰编辑器草稿及正常8名招募规则；不外推此前Console或动作验收结论。
