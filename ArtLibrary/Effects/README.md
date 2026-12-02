# AI特效知识库

这是技能编辑器使用的可检索资料库。事实、名称推断、观察证据、用途建议和运行验收分别记录；完整原包与预览工程保留在 `E:/Art/effect-library`，不进入正式EffectPackage。

首版覆盖：4包、1872个Prefab索引、123组实际代表观察说明。1871条有图，1条加载失败；351条有Linear六时间点采样，其余1520条有Gamma单帧概览。316条代表经过图像实看，组说明不代表每个变体相同。4条预览阻塞、128条待适配（含123条缺源呈现脚本）；35条道具/掉落参考默认不参与战斗选型。统计见`capture-audit.json`。

## AI使用入口

通过当前Unity MCP技能编辑器命令调用：

```json
{"command":"effect_library","arguments":{"query":"水系 命中","limit":8}}
```

查询不打开或修改技能文档，不需要丢弃或保存草稿。结果含稳定EffectId、效果组、说明、证据位置和验证状态。`action=detail,id=<EffectId>`取单项完整资料；`action=groups,id=<groupId>`取效果组说明与证据；`action=groups,query=<关键词>,offset=0,limit=8`按组检索。

脱离Unity也可运行：

```powershell
python Tools/EffectLibrary/query.py "水系 命中" --limit 8
python Tools/EffectLibrary/query.py "毒雾" --limit 8
python Tools/EffectLibrary/query.py --id "<EffectId>"
```

人工入口：Unity菜单 `Little Game/Skills/AI特效知识库`。同一份JSON驱动窗口和AI查询；不维护另一套脱节说明。

## 数据文件与事实边界

- `packages.json`：4个实际下载包的来源路径、原包SHA256与提取资产数。Sword 3.0作为当前候选，2.3.3原包保留而不重复计数。
- `sources.json`：实际下载版本与来源入口；和商店最新版分开记录。
- `effects.json`：全部Prefab条目，包含非战斗/演示候选，不能把总条目数当独立可用战斗效果数。每项保留源GUID、哈希、源路径和观察状态。
- `groups.json`：主题/形状分类和组说明，保留组成员ID；组内条目不自动互换。名称推断与实际视觉审核分开。
- `atlas-index.json`（生成后）：完整成员采样峰值总览、多帧代表图和证据路径；图片在外部库，索引进入项目。
- `observation-import.json`：独立观察工程的来源隔离、GUID映射和省略脚本记录。缺必要脚本的观察须标记不完整，不能当原效果全部表现。

`visualReview=pending`意味着尚不能仅凭分类文字判断视觉；`captured-unreviewed`只说明已采样。组级代表图审核不等同逐个效果完整循环审核。手机和具体技能验证独立。自然时长、精确命中时机、形状和方向没有测量时保留未知，不默认0。

默认检索排除已识别的静态道具参考；CLI加`--include-references`或MCP传`includeReferences=true`可查完整参考条目。已知不可见/待适配候选会降级并附qualityFlags，避免只按名称优先推荐。特点说明中的禁用情形不会直接当作正向关键词。

历史组审核使用Gamma图，证据按不可变图片路径保留。351条Linear六帧补采完成，单项previewStrip优先显示Linear，不冒充旧审核依据；水斩/电盾/毒盾3组另有`linear-supplement-review.json`复看。水环斩另有本项目实际Linear技能编辑器双阵营证据。观察图未使用完整Bloom/战场配置，不等于最终美术验收。

## 选择后的使用

1. 先检索用途与阶段，查看组说明和单项动态证据，比较候选而不是按英文名猜。
2. 无`runtimeAddress`时，尚不能将源路径直接填入正式Timeline。
3. 用 `python Tools/EffectLibrary/prepare_effect.py <EffectId> --address <logical_name>` 生成依赖迁入计划，默认不写入。明确需要选用时再用`--apply`写独立副本；存在未解决资产依赖或脚本时拒绝迁入，已有不同内容拒绝覆盖。
4. 迁入不代表通过。检查Shader/URP、角色尺度和朝向、PlayEffect/PlayBullet/PlayHit具体轨道、重播/拖动/停止/HitStop/池化，随后实战验证。
5. 真实命中、伤害和目标仍由本项目规则控制。源包不覆盖运行玩法。

运行样本：`toon-fire-water-2.0/a0ea55d783750cb4ca06c668209bf7ce` → `fx_library_water_sword_slash`。`action=prepared_status,id=<EffectId>`检查运行资源；detail中的editorRecipe仅为骑士试样。试后已恢复骑士原技能。HitStop下Shader时间、自然停止与实战池化待验。

更新顺序：`describe_library.py` → `make_atlas.py` → `apply_reviews.py` → `audit_observations.py` → `verify_catalog.py`。新增实看说明写review-notes或super-review-notes*.json；审核锚点不随重采自动改写。

长期规则：`Docs/Design/skill-effect-library-rules.md`。后续42席技能制作直接查询此库，选中后逐项适配验证，无需等待全库每个变体实战通过。
