from pathlib import Path
import json
ROOT=Path('E:/Project/little-game'); OUT=ROOT/'Reports/Design/20261201-unit-roster'
d=json.loads((OUT/'expanded-roster.json').read_text(encoding='utf-8'))
intro='''# 角色池扩充与外形匹配方案

日期：2026年12月1日。当前设计提案，未改运行配表。

用户要求每个种族和每个职业至少6名不同可招募角色，并且形象符合种族、职业。建议以43个候选席位继续选型：28个已定位本地模型，15个是外部包的选型候选。人数达到的是设计覆盖，不是43名已可运行或已经通过美术验收；淘汰任何候选后都要重新检查缺口。

## 本轮采用的筛选规则

- 人类必须是人类面容与身体；精灵先选带明确精灵特征的人形。稻草人、花仙和普通植物不再默认算精灵，只保留为未来自然精怪或造物候选，未新增种族。
- 骑士优先重甲、盾牌、剑枪及防御姿态，坐骑是可选外观。天然甲壳不能单独作为骑士依据，海螺和蟹类本轮先列战士。
- 射手要看得出弓、弩或投掷武器，且具有对应远程普攻动作。法师和术士需要施法轮廓与动作；治疗、吸血属于本项目后续技能设计，不由源模型名称自动成立。
- 星级不要求换模型。可以三阶段，也可以同一模型加星级标识和小幅视觉缩放。只做表现缩放时，导航半径、碰撞和射程不应跟着自动变化；幅度待Unity竖屏对比。
- 同一角色一二三星、单纯改色、同一源prefab的复制、敌方版本、Root Motion与In Place版本，均只计一个角色。
- 同包模块化角色必须在头脸、衣装、武器或坐骑上形成明显差别，配合独立定位。下表精灵七项是七种装配需求，尚不能把商品页33个预制体直接认作33名英雄。
- 保留敌我共享机制，是否进招募池另行配置。本轮不为满足人数而把无武器的村民、普通蜥蜴、仅有贴图的2D怪物硬塞进角色池。

用户提供的骑士参考就是本轮查看的Toon RTS Units Elves预览。图中重甲、盾枪和骑乘方向适合骑士，可与现有赤蔷骑士并列比较；用户仅提出可选方向，未决定替换现有角色或整体换风格。

## 种族与职业覆盖

| 种族 | 候选数 | 本地模型 | 外部候选 | 羁绊方向 |
| --- | --- | --- | --- | --- |
'''
traits={'人类':'增加法力','亡灵':'概率复活一次','精灵':'闪避','海族':'增加魔抗','野兽':'增加攻击力','兽人':'增加攻速，无残血前提'}
for race,count in d['counts']['races'].items():
    local=sum(x['race']==race and x['availability']=='local_source' for x in d['candidates'])
    intro+=f'| {race} | {count} | {local} | {count-local} | {traits[race]} |\n'
intro+='''
| 职业 | 候选数 | 羁绊方向 |
| --- | --- | --- |
'''
traits={'骑士':'增加护甲','战士':'增加生命','射手':'增加攻击距离，不再默认加攻速或破甲','法师':'降低敌方魔抗，不再在两种方案间悬置','刺客':'暴击与突袭方向，具体羁绊待定','术士':'回血；周期治疗和伤害吸血尚待选择'}
for job,count in d['counts']['jobs'].items(): intro+=f'| {job} | {count} | {traits[job]} |\n'
intro+='''
战士人数偏多，是现有近战兽类和兽人的自然分布；不强行改成射手或骑士。可在最终选型时删减重复战士，但要保证每个种族仍至少6名。原24名草案人数不足，且精灵归类已撤回；本表按新要求重新计算覆盖。实际招募权重、费用分档和技能差异仍需设计，不能把43名均匀塞入商店后沿用旧升星概率。

## 实物外观对照

下图是已查看的官方商品图浏览器截图，用来审阅外形。它们不是本项目Unity接入截图；商品中的场景、颜色变体和多个星级均不另计角色。

### 精灵与骑士方向

![精灵及骑士候选预览](../../Reports/Design/20261201-unit-roster/elves-official-preview.png)

图中金甲、蓝银甲、绿色皮甲构成不同装备方向。盾牌、长枪、剑与坐骑适合骑士候选，弓手与法杖角色各自归类。当前比例比KayKit更修长，不能仅凭商品图认定混用效果更好。选择一名步行盾卫与一名枪骑，同机位对照现用Knight后再决定是否采用。

[Toon RTS Units Elves官方页面](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685?locale=zh-CN)列有步兵、枪兵、弓手、法师及骑乘动作，并提供模块化装配。当前页面版本是Unity 6000.5，必须先确认可得资源版本及2022.3导入情况，不升级本项目去迁就素材。

### 海族方向

![海族候选预览](../../Reports/Design/20261201-unit-roster/sea-official-preview.png)

鱼人、鲨鱼人、章鱼、海龟的水生身份清楚。预览里部分角色的护目镜、炮管、现代服装与现有遗迹奇幻风格不完全一致，候选表要求挑选或调整装配，不能整包不加筛选直接迁入。

![持刀鱼人的实际商品外观](../../Reports/Design/20261201-unit-roster/fish-man-official-preview.png)

这张持刀Fish Man更适合近战或刺客，不作为射手。候选表的潮叉投手另选Fish Merman，其作者说明包含三叉戟投掷动作。Fish、Fish Man、Fish Merman属于同一进化家族，本轮只计一个鱼人身份。鲨鱼也只计一个身份，固定步行形态即可，避免一星必须在陆地上游泳。

[Pack10作者说明](https://www.meshtint.com/products/monsters-ultimate-pack-10-cute-series)与[Fish Man作者页](https://www.meshtint.com/products/fish-man-cute-series)。

### 野兽方向

![野兽候选预览](../../Reports/Design/20261201-unit-roster/beasts-official-preview.png)

猫、犬和鼹鼠各自按一个家族计数。雷纹灵猫可固定电系阶段，咬击和扑击的战犬适合战士，钻地鼹鼠适合刺客。商品图里的仙人掌和骷髅不算野兽候选。

[Pack03作者说明](https://www.meshtint.com/collections/ultimate-packs-cute-series/products/monsters-ultimate-pack-03-cute-series)。

### 兽人方向

![兽人候选预览](../../Reports/Design/20261201-unit-roster/orcs-official-preview.png)

兽人的头脸、体型与装备区别明确；前景红袍持杖角色是补兽人法师的方向，与本地Warlock做不同装束和技能。其余外部步兵、弓手不重复充进本地已有酋长、斗士和猎头者。

[Toon RTS Units Orcs官方页面](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-orcs-78906)。当前版本同样列Unity6000.5；角色包未获取，需核对兼容版本和动作。

## 候选角色清单

仅赤蔷骑士名称已获用户认可。其余都是讨论称呼，角色身份、外形、职业、技能和费用还要逐个审阅。本地模型表示文件已定位，外部候选表示具体包和形象已找到，均不等于已完成新角色制作。

'''
tail='''
## 授权素材检查补充

本轮继续检查了已授权PELibDemo和AutoClash，不只看当前UnitPackage：Cute Series八家族、Zelda模型与动作、Characters亡灵兽人、两套Polyart怪物、ModelNew、PELibDemo GameAsset角色预制体。ModelNew中确有BoneGuard装配prefab，补充了此前只检查Characters目录时未找到prefab的记录。许多ModelNew、BackupModel、GameAsset Old条目只是同一源模型的游戏装配，不重复计数。

PELibDemo Art/Pixelazia Monsters是2D体系，未纳入本项目3D单位扩充。收藏室Quaternius目录中的Ultimate Monsters仅有目录预览和历史上游配额受限记录，本轮未发现该包本地下载模型，未把它的宣传角色计入已拥有数量。现用KayKit Free内容边界不变。

本地已看Zelda的people.jpg，重甲、法袍、巫帽和人类面容能作为初筛依据；其他新本地模型仍需Unity逐个出图。源模型加游戏prefab不能算两个角色。机器清单保留路径和候选状态，方便后续逐项替换及重算覆盖。

## 外部获取清单

| 外部资源 | 本轮用途 | 查询时价格 | 获取和兼容状态 |
| --- | --- | --- | --- |
| Toon RTS Units Elves | 精灵七种装备与战斗方向 | 官网商店约US$30，地区币种可能不同 | 未获取；当前Unity6000.5，需要兼容版本或静态资源适配核验 |
| Toon RTS Units Orcs | 红袍兽人法师一个缺口 | 商店英文页面US$25 | 未获取；当前Unity6000.5，不为一名角色默认购买整套 |
| Cute Pro Monsters Pack10 | 章鱼、海龟、鲨鱼、鱼人四个家族 | 作者US$129.99 | 未获取；作者列Unity2022.3.7，Built-in材质需URP适配 |
| Cute Monsters Pack03 | 猫、犬、鼹鼠三个家族 | 作者US$121.90 | 未获取；作者列Unity2019.4.13及以上，仍须导入验证 |
| 单体Fish Man | 可替代鱼人近战选型，不额外增加家族人数 | 作者US$14.90 | 未获取；本轮没有用它补射手人数 |
| 单体Shark Pirate Humanoid | 不要求三阶段时，可只取步行鲨鱼人 | 作者US$16.90 | 未获取；与Pack10中鲨鱼家族避免重复获取 |

上述是具体资源候选，不是购买指令或费用预算。用户可提供所需资源；优先比较单体获取和本地替代。若整包已有，不再重复获取单体。当前没有足以直接替代精灵七项和新增海族四项的已授权本地模型，因此不能再把“本地数量很多”当作没有缺口。

备选还查了Infinity PBR的Low Poly Humans Elves Orcs，确有精灵、人类和半兽人，但当前作者要求Unity6且比例偏写实，未加入主表；不把半兽人直接当成目标兽人。高面数写实Orc Pack、2D精灵与圣诞精灵均不适合当前基线，未采用。筛选只用官方商店和原作者资料，没有下载第三方转载包。

## 需要保留的角色与规则

稻草人、花仙、种子植物仍是高价值的非人形储备。暂不归精灵不等于弃用；后续可以讨论自然精怪或造物种族，但新增种族也需要至少6名，不为了三名角色立即增加半成品羁绊。树人、蘑菇等可作为后续同主题候选，须另行审阅。

当前人口7不变，六人羁绊有构筑取舍，九人羁绊仍不可达。角色池增加后要一起重算招募权重与三合一出现频率，避免池子变大却仍要求十波正常升三星。

亡灵仍需规则层待复活状态，最后敌人触发复活不能提前发奖励，最后我方触发也不能提前判负。仅允许一次的重置周期、回血数值和羁绊受益范围仍未定，详见前一份规则分析。

## 后续验收顺序

先比较骑士实物图：现用赤蔷骑士、重甲人类、精灵盾卫和枪骑各一名。随后看精灵装备差异与非人形海族，确认形象后逐个定名和技能。外部包到位前，保留明确来源与未获取状态，不写成已经接入。

每轮淘汰、替换或改职业后用expanded-roster.json重算各类人数，缺少6名时继续补素材。Unity验收检查竖屏轮廓、同场风格、材质、武器与发射挂点、移动与攻击动作、星级视觉、实际招募和合成。当前本轮仅做盘点、官方图片初筛和文档，未导入新模型、未修改玩法、未构建手机。
'''
tables=(OUT/'expanded-tables.md').read_text(encoding='utf-8')
(ROOT/'Docs/Design/2026-12-01-expanded-unit-roster.md').write_text(intro+tables+tail,encoding='utf-8')
print('Expanded report written')
