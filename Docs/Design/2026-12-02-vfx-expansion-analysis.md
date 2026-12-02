# 2026-12-02 战斗特效资源扩充分析

用户要求分析现有资源是否足够，并允许调研 Asset Store 付费和官方免费候选。本轮只做盘点和购买建议，没有下载、采购、导入、重建特效或修改技能。所有优先级为建议，不是已确认采购或技能设计。

## 结论

建议有针对性扩充，同时先充分筛选已有库。目前的重复感既来自接入范围小，也来自主题覆盖不足的可能；不能仅凭 Prefab 数量认定已经够用，或直接认定所有主题都缺失。

对42席制作清单，优先检查近战的挥斩/突刺/爪击、海族的水流/水花/冲击、蜘蛛及亡灵的蛛网/毒/诅咒/灵魂。普通命中、雷冰弹体、光环、法阵和治疗已有基础。完整技能尚未定案，168个编辑槽不代表需要168个独立特效；被动可共用状态表现，多段技能也可能需要多个组件。

## 现有资源：实际只读盘点

源：`E:/Project/PELibDemo/Assets/Art/3D/Hovl Studio`。该源在项目资源目录中已有授权登记，本轮不改变源文件。机器清单：`Reports/Art/20261202-vfx-expansion/inventory.json`。

| 源目录 | Prefab文件数 | 解释 |
| --- | ---: | --- |
| AAA Projectiles Vol 1 | 134 | 包含Flash、Hit，以及同编号的2D/碰撞/Transform投射物版本；不是134种独立弹体 |
| Magic circles | 25 | 含一次播放和循环版本 |
| RPG VFX Bundle | 18 | Buff、Debuff、Heal、Punch Hit等；仅指本地现存内容，不推断商店最新版总量 |
| AOE Magic spells Vol.1 | 17 | 含陨石、地刺、冰、雷、刀刃、叶片等 |
| Map track markers VFX | 14 | 路径/标记类，不能等同英雄战斗技能 |
| 3D Lasers Pack | 11 | 包含演示交互Prefab；筛选时须剔除演示用途 |
| 合计 | 219 | 文件数量，非独立视觉数量、可用数量或移动端验收数量 |

当前 `SkillEffectAssetBuilder.cs` 精确配置40个EffectId，引用18个不同源Prefab，`Assets/Package_Effect/Low/Base` 实际也有40个Prefab。历史文档出现39个的旧统计，本轮按现状记录40。既有生成器大量通过同源和尺寸差异复用，如盾斩/盾击、箭矢变体、治疗/护盾光环等。当前已有自产可读箭矢/雷球/冰晶覆盖，也不能把40个入口简单等同18种最终视觉。

此前提取清单 `Reports/Art/skill-effects-migration.json` 记录18源、199文件。剩余源库未完成全量视觉目录、依赖检查、URP适配或手机验证。本轮没有逐项播放219个Prefab，所以主题缺口是根据现有接入和候选角色需求提出的重点审查方向，不能声称已证实库中完全没有水、毒或亡灵效果。

## 建议补齐的视觉组件

| 优先级 | 方向 | 使用目的 | 现有资源处理 |
| --- | --- | --- | --- |
| 高 | 剑斧挥斩、突刺、重击、爪击 | 区分骑士/战士/刺客及野兽攻击方向与力度 | Flower slash/Knives可先筛，避免全角色沿用同一发光弧 |
| 高 | 水花、水流、潮汐冲击 | 为海族提供形状辨识，不只靠蓝色光球 | 先检查现有编号弹体，再评估专门水火包 |
| 高 | 蛛网、毒液、毒雾、诅咒、魂火/灵魂 | 区分蜘蛛及亡灵候选的技能主题 | 现有Debuff/法阵可作基础，不能只改成绿色/紫色就算完成 |
| 中 | 治疗、护盾、增益/减益状态 | 保持持续状态清楚，避免遮挡角色 | 优先复用已有Heal/Buff/Magic shield；免费包再补 |
| 中 | 土石、冲锋、落地、范围预警 | 重装与野兽的力量感，以及危险区读图 | 先筛现有地刺/爆发；预警可另做简单规则形状 |
| 低 | 更多通用雷冰弹体、科幻激光 | 当前资源已有较多相关基础 | 暂缓同类大包购买 |

## 已核实的官方候选

2026-12-02经浏览器打开 Asset Store 商品页核对。以下美元价格为本次浏览器地区所显示的**含税价**，不是搜索摘要价或承诺成交价。未登录领取，未取得新资源许可。兼容性和移动平台支持均为商品页声明，没有在本工程或BRA-AL00上实测。

| 候选 | 页面价格 | 已核实内容 | 建议 |
| --- | --- | --- | --- |
| [Magic Effects FREE — Hovl Studio](https://assetstore.unity.com/packages/vfx/particles/spells/magic-effects-free-247933) | 免费 | 页面列法阵4、光环7、命中7、传送门4、AOE11、爆炸3、火花18、斩击6、护盾3、烟9、环境4；列出Unity2022.3.12及URP兼容，通过转换流程适配 | 第一批免费筛选；作者与已有库一致，但要检查与现有内容是否重复 |
| [Cartoon FX Remaster Free — Jean Moreno](https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565) | 免费 | 商业系列四包选样；明确支持手机、URP及Unity2022；保留自定义Shader能力 | 第一批风格/手机成本对照样本 |
| [Sword slashes PRO — Hovl Studio](https://assetstore.unity.com/packages/vfx/particles/sword-slashes-pro-173450) | $22 | 描述列22种斩击＋11连招；独立斩击特效，并非自动跟随武器的拖尾系统；2022.3.12/URP及移动平台支持；版本3.0 | 如首购一套，优先列此项。覆盖近战组件，仍需逐角色匹配轨迹、挂点与命中帧 |
| [Epic Toon VFX 4 - Fire and Water effects — Hovl Studio](https://assetstore.unity.com/packages/vfx/particles/epic-toon-vfx-4-fire-and-water-effects-279952) | $25.30 | 12个水火特效；列出2022.3.12/URP兼容、全平台支持及可调尺寸/时间/颜色；版本3.0 | 海族视觉不足时的专项候选；不据名称假定覆盖全部6名海族 |
| [Cartoon FX Remaster — Jean Moreno](https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-4010) | $33 | 50+基础效果及多种变体，含爆炸/烟火/水花/魔法/电；明确手机、Unity2022、URP；自定义粒子网格降低Overdraw | 免费版实景适合后，再考虑作统一通用辅效库 |
| [Epic Toon FX — Archanor VFX](https://assetstore.unity.com/packages/vfx/particles/epic-toon-fx-57772) | $44 | 页面总览称1323效果，中文旧描述仍写930/300+独特效果；含较多颜色、用途和版本变体；列URP兼容 | 广覆盖备选，当前购买优先级低于近战/水系专项。不把上千Prefab当上千种技能 |

注意两套名字相近的商品：Hovl的 **Epic Toon VFX 4** 和 Archanor的 **Epic Toon FX** 是不同作者、不同商品。

Hovl两套付费候选均列出 `Support package for Hovl Studio assets (Only for Unity below 2023)` 依赖，页面显示$5.49；Sword描述同时称购买作者资源可免费取得支持包，并有Unity2022默认支持的说明。本工程恰为Unity2022，购买前应核实下载版本和免费支持包权益，不能承诺只付主包价格就必然无额外条件。两套主包当前合计$47.30，另留支持包权益待核实。

另一次搜索跳转到 [Stylized Fire Spells](https://assetstore.unity.com/packages/vfx/particles/spells/stylized-fire-spells-430956)：页面仅列Unity6000.0.67及原始Unity6版本，本轮不将其作为Unity2022项目的直接购买推荐。没有用它冒充毒系候选，也没有找到并验证适合本工程的毒/蛛网专项首购包。

## 推荐执行顺序与验收

1. 在Assets/StreamingAssets和所有打包采集目录之外归档已有219项，建立视觉目录和分类；源只读。134个投射物文件按视觉家族归并，避免重复盘点。
2. 筛选两套官方免费包，取得许可并登记来源后，在隔离预览环境与现有角色对照；按已存在的技能需求选样。
3. 若近战仍欠缺，优先考虑Sword slashes PRO；水系不足再考虑Epic Toon VFX 4。通用Cartoon系列等免费版试样后再决定，不同时购买两个大通用库。
4. 每套先选代表效果进入本项目实际战斗镜头：近战弧/命中、水冲击、毒/诅咒状态、治疗/护盾。统一尺寸、亮度、时长和地面范围；挂点、发射及命中帧以Timeline和规则为准。表现包不接管伤害、寻敌或投射物命中规则。
5. 保留特效必要的自定义Shader/Shader Graph实现并验证URP14，不将所有材质直接换成URP/Particles/Unlit。角色继续既有Roco管线。检查3D Linear和Bloom下的白化、透明叠加及缩小后的辨识。
6. 仅选中效果及必要依赖迁入EffectPackage。用实际多单位同屏场景测粒子数量、透明覆盖、Draw Call、池化回收和手机帧耗；商品标注“Mobile”不等于本工程已通过。暂不规定未经测量的性能阈值。

本轮只做文件盘点和网页核验，没有Unity播放、219项视觉验收、手机构建或性能结论。没有修改42席身份、技能机制、正常招募、CSV或现有Timeline，也没有购买/领取资源。
