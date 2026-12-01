# 角色池扩充与外形匹配方案

后续素材修复：[H05～H09实际新装配与短段动作](2026-12-01-zelda-candidate-repair.md)，原身份、名字、种族职业与43/42席条件方案不变，新增candidateAssemblyReview证据字段，不代表已正常可招募。

日期：2026年12月1日。当前设计提案，未改运行配表。

继续优化：另列[42席条件提案](2026-12-01-roster-optimization-proposal.md)，以蜘蛛王、新包角冠骨咒师及兽人重盾补位，规避本轮发现的失效和近似身份。该提案账面每族每职至少6名，但身份和完整装配未全部验收；原43席和下文历史统计仍保留。

后续本地28席已补实际外观审阅，见[本地角色审阅](2026-12-01-local-roster-visual-review.md)。27席取得可见模型、B03源网格失效；S02海族归属、O01/O03独立身份、U08术士职业及部分人类骑士装配仍待审，原43席账面覆盖不能视为全部通过。原身份与用户备注保留，仅在JSON新增localReview证据字段。

资源到货更新：用户已提供E:/Art/plugins内四包。原文15个外部候选已全部有项目Shader实图，共制作22个模型形态，并补看两名替补；仍未完成全部角色实战验收。实施顺序见[接入渲染计划](2026-12-01-unit-import-and-render-plan.md)，最新逐角色实图、升星对应与计数取舍见[升星与角色审阅](2026-12-01-star-appearance-and-roster-review.md)。

升星更新：用户认可部分角色可以步行→骑乘等造型变化表现升星，也继续允许同模型。具体角色和星级对应尚未逐个确定；43席仍是身份待审的候选数，不能把骑乘形态或各阶段直接作为新增身份。

用户要求每个种族和每个职业至少6名不同可招募角色，并且形象符合种族、职业。建议以43个候选席位继续选型：28个已定位本地模型，15个来自新到本地包的选型候选。人数达到的是设计覆盖，不是43名已可运行或已经通过美术验收；淘汰任何候选后都要重新检查缺口。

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

| 种族 | 原草案候选数 | 原有模型 | 新包候选 | 羁绊方向 |
| --- | --- | --- | --- | --- |
| 人类 | 9 | 9 | 0 | 增加法力 |
| 亡灵 | 8 | 8 | 0 | 概率复活一次 |
| 精灵 | 7 | 0 | 7 | 闪避 |
| 海族 | 7 | 3 | 4 | 增加魔抗 |
| 野兽 | 6 | 3 | 3 | 增加攻击力 |
| 兽人 | 6 | 5 | 1 | 增加攻速，无残血前提 |

| 职业 | 候选数 | 羁绊方向 |
| --- | --- | --- |
| 骑士 | 6 | 增加护甲 |
| 射手 | 6 | 增加攻击距离，不再默认加攻速或破甲 |
| 法师 | 7 | 降低敌方魔抗，不再在两种方案间悬置 |
| 刺客 | 6 | 暴击与突袭方向，具体羁绊待定 |
| 战士 | 11 | 增加生命 |
| 术士 | 7 | 回血；周期治疗和伤害吸血尚待选择 |

战士人数偏多，是现有近战兽类和兽人的自然分布；不强行改成射手或骑士。可在最终选型时删减重复战士，但要保证每个种族仍至少6名。原24名草案人数不足，且精灵归类已撤回；本表按新要求重新计算覆盖。实际招募权重、费用分档和技能差异仍需设计，不能把43名均匀塞入商店后沿用旧升星概率。

最新身份审阅发现E04步行弓手与E05骑射很适合作为同一角色升星。若合并，精灵降为6仍达标，射手降为5需补位。优先提出H10「翎羽猎手」人类射手，复用项目已有不同模型；E08「日耀弓卫」头盔精灵弓手仅作第二替补。此方案仍为43名候选，人类10/精灵6，其余种族不变，射手恢复6；尚未确认实施，原表保留供对照，不能同时累计原E05与其升星替代。实图与条件统计见最新审阅文档及JSON的identityPlanOptions。

## 实物外观对照

下图是已查看的官方商品图浏览器截图，用来审阅外形。它们不是本项目Unity接入截图；商品中的场景、颜色变体和多个星级均不另计角色。

### 精灵与骑士方向

![精灵及骑士候选预览](../../Reports/Design/20261201-unit-roster/elves-official-preview.png)

图中金甲、蓝银甲、绿色皮甲构成不同装备方向。盾牌、长枪、剑与坐骑适合骑士候选，弓手与法杖角色各自归类。当前比例比KayKit更修长，不能仅凭商品图认定混用效果更好。选择一名步行盾卫与一名枪骑，同机位对照现用Knight后再决定是否采用。

[Toon RTS Units Elves官方页面](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685?locale=zh-CN)列有步兵、枪兵、弓手、法师及骑乘动作，并提供模块化装配。此前商店最新页面列Unity6000.5；本次实际收到1.1旧版，按该包实际导入结果判断2022.3兼容性。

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

[Toon RTS Units Orcs官方页面](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-orcs-78906)。此前商店最新页面列Unity6000.5；本次实际收到1.3.1旧版，需在2022.3检查该包动作与导入。

## 候选角色清单

仅赤蔷骑士名称已获用户认可。其余都是讨论称呼，角色身份、外形、职业、技能和费用还要逐个审阅。本地模型表示文件已定位，新到包候选已制作隔离试样，均不等于已完成新角色制作或加入商店。下表官网链接继续保留为来源入口；对应Unity模型和动作实图见最新审阅文档。

## 人类候选

| ID | 角色称呼草案 | 职业 | 外形依据 | 来源状态 | 仍需处理 |
| --- | --- | --- | --- | --- | --- |
| H01 | 赤蔷骑士 | 骑士 | 人类面容、重甲、头盔和红色胸饰 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Knight/Knight.prefab) | 已有实战模型；新版技能与职业另议 |
| H02 | 游侠 | 射手 | 人类弓手、远程武器 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Ranger/Ranger.prefab) | 已有实战模型；新版技能与职业另议 |
| H03 | 雷法师 | 法师 | 人类施法者、法师服饰 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Mage/Mage.prefab) | 已有实战模型；新版技能与职业另议 |
| H04 | 无帽盗贼 | 刺客 | 人类轻装近战 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Rogue/Rogue.prefab) | 已有实战模型；新版技能与职业另议 |
| H05 | 圣殿卫士 | 骑士 | 人类面容、圣殿甲胄 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Zelda/Model/TemplarSK.FBX) | 补盾牌和防御动作；与赤蔷骑士做轮廓区分 |
| H06 | 重铠卫士 | 骑士 | 封闭头盔、厚重肩甲 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Zelda/Model/HeavyKnightSK.FBX) | 本地预览确认重甲轮廓；补剑盾或重武器 |
| H07 | 铁锋战士 | 战士 | 人类战斗盔甲、近战装备方向 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Zelda/Model/WarriorSK.FBX) | 与两名骑士区分攻击姿态和武器 |
| H08 | 奥术医师 | 术士 | 人类法袍施法者 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Zelda/Model/WizardSK.FBX) | 需法杖与治疗表现；不是源包自带治疗技能 |
| H09 | 战地咒医 | 术士 | 人类巫帽、异于Wizard的长袍与脸部 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Zelda/Model/BattleMageSK.FBX) | 需治疗/吸取生命的表现，与H08做不同定位 |

## 亡灵候选

| ID | 角色称呼草案 | 职业 | 外形依据 | 来源状态 | 仍需处理 |
| --- | --- | --- | --- | --- | --- |
| U01 | 骷髅战士 | 战士 | 骷髅与近战装备 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Skeleton_Warrior/Skeleton_Warrior.prefab) | 已有实战模型；新版技能与职业另议 |
| U02 | 骷髅弩手 | 射手 | 骷髅远程单位 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Skeleton_Minion/Skeleton_Minion.prefab) | 已有实战模型；新版技能与职业另议 |
| U03 | 骷髅冰法 | 法师 | 骷髅施法者 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Skeleton_Mage/Skeleton_Mage.prefab) | 已有实战模型；新版技能与职业另议 |
| U04 | 骷髅盗贼 | 刺客 | 骷髅轻装近战 | [本地模型](E:/Project/little-game/Assets/Package_Unit/Low/Base/Skeleton_Rogue/Skeleton_Rogue.prefab) | 已有实战模型；新版技能与职业另议 |
| U05 | 骨盾卫士 | 骑士 | 骷髅盾卫；存在DropShield模型 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/ModelNew/BoneGuard.prefab) | ModelNew有装配prefab，须查依赖并剥离原游戏脚本 |
| U06 | 巫妖 | 法师 | 独立亡灵施法者 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/004_Undead_Lich/004_Undead_Lich.prefab) | 与U03区分控制和爆发主题 |
| U07 | 游魂 | 术士 | 幽灵轮廓；不按人类改色计数 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Ghost%20Cute%20Series/Prefabs/Ghost.prefab) | 可做生命吸取；漂浮仅作表现，不新增空军规则 |
| U08 | 怨灵 | 术士 | 另一套幽魂模型 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/RPGMonsterWave02Polyart/Prefabs/SpecterDefault.prefab) | 须与Ghost同机位比较；造型过近则保留其一并补替代 |

## 精灵候选

| ID | 角色称呼草案 | 职业 | 外形依据 | 来源状态 | 仍需处理 |
| --- | --- | --- | --- | --- | --- |
| E01 | 银盾守卫 | 骑士 | 蓝银甲、长盾和剑 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685) | 步行盾卫，须检验头身比；源包已收到，装备选型尚需核对 |
| E02 | 金叶枪骑 | 骑士 | 金甲、坐骑、长枪和盾 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685) | 用户图示候选；骑乘外观不等于替换现有骑士；源包已收到，装备选型尚需核对 |
| E03 | 林锋枪卫 | 战士 | 长枪、步兵甲胄 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685) | 使用步兵/枪兵动作；源包已收到，装备选型尚需核对 |
| E04 | 翠林长弓 | 射手 | 尖耳人形、弓和箭袋 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685) | 步行弓手；源包已收到，装备选型尚需核对 |
| E05 | 逐风骑射 | 射手 | 精灵弓手加坐骑 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685) | 与E04须有独立轮廓和技能，不仅换配色；源包已收到，装备选型尚需核对 |
| E06 | 星辉法师 | 法师 | 冠饰、法袍、宝石法杖 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685) | 法术输出主题；源包已收到，装备选型尚需核对 |
| E07 | 林泉祭司 | 术士 | 自然配饰、绿色法袍和法杖 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685) | 从独立装配选型；治疗技能需本项目制作；源包已收到，装备选型尚需核对 |

## 海族候选

| ID | 角色称呼草案 | 职业 | 外形依据 | 来源状态 | 仍需处理 |
| --- | --- | --- | --- | --- | --- |
| S01 | 甲壳斗士 | 战士 | 背壳、双钳的寄居蟹 | [本地模型](E:/Project/PELibDemo/Assets/Art/3D/Monsters%20Ultimate%20Pack%2002%20Cute%20Series/Spike/Hermit%20King%20Cute%20Series/Prefabs/Hermit%20King.prefab) | 由旧甲壳骑士候选改作战士；不要只因壳硬就归骑士 |
| S02 | 潮汐蛇妖 | 刺客 | 蛇妖轮廓 | [本地模型](E:/Project/PELibDemo/Assets/Art/3D/Monsters%20Ultimate%20Pack%2002%20Cute%20Series/Snake/Snake%20Naga%20Cute%20Series/Prefabs/Snake%20Naga.prefab) | 需看实际图确认海族主题与突袭动作，普通陆蛇不能仅改名充数 |
| S03 | 深潮钳卫 | 战士 | 独立蟹怪 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/RPGMonsterWave02Polyart/Prefabs/CrabMonsterDefault.prefab) | 与S01比较轮廓，不能只做高低费同技能 |
| S04 | 礁甲巨龟 | 战士 | 海龟或Titan Turtle的明确龟类轮廓 | [外部候选](https://www.meshtint.com/products/monsters-ultimate-pack-10-cute-series) | 优先挑非现代枪械装配；单形态也可 |
| S05 | 潮叉投手 | 射手 | Fish Merman、三叉戟与投掷动作 | [外部候选](https://www.meshtint.com/products/monsters-ultimate-pack-10-cute-series) | 射手以投掷为普攻，需三叉戟离手与返回表现；不拿持刀Fish Man充射手 |
| S06 | 鲨齿海盗 | 战士 | 鲨鱼头、鳍、粗壮双足 | [外部候选](https://www.meshtint.com/products/monsters-ultimate-pack-10-cute-series) | 使用可步行的Shark Humanoid，不要求水中游泳形态 |
| S07 | 深海咒师 | 法师 | 章鱼触手、多臂施法 | [外部候选](https://www.meshtint.com/products/monsters-ultimate-pack-10-cute-series) | 优先选择魔法向装配，避免商品图现代护目镜和炮管破坏主题 |

## 野兽候选

| ID | 角色称呼草案 | 职业 | 外形依据 | 来源状态 | 仍需处理 |
| --- | --- | --- | --- | --- | --- |
| B01 | 月牙猎手 | 刺客 | 狼或狼人 | [本地模型](E:/Project/PELibDemo/Assets/Art/3D/Monsters%20Ultimate%20Pack%2002%20Cute%20Series/T/Werewolf%20Cute%20Series/Prefabs/Werewolf.prefab) | 可固定一个阶段，保留猛扑动作 |
| B02 | 沟渠潜猎者 | 刺客 | 鼠类刺客 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/RPGMonsterWave02Polyart/Prefabs/RatAssassinDefault.prefab) | 检查匕首或爪击动作和伏低姿态 |
| B03 | 血翼蝠 | 术士 | 活体蝙蝠 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/RPG%20Monster%20Wave%20Polyart/Prefabs/PolyartDefault/Bat.prefab) | 吸取生命体现术士回血；不将活蝙蝠硬归亡灵 |
| B04 | 雷纹灵猫 | 法师 | Cat Lightning或Cat Bolt的猫形与雷电主题 | [外部候选](https://www.meshtint.com/collections/ultimate-packs-cute-series/products/monsters-ultimate-pack-03-cute-series) | 可固定单形态；魔法投射与法术表现需接入 |
| B05 | 獠牙战犬 | 战士 | Dog Bowwow的犬形近战轮廓 | [外部候选](https://www.meshtint.com/collections/ultimate-packs-cute-series/products/monsters-ultimate-pack-03-cute-series) | 用咬击、扑击，不强塞人形挥剑动作 |
| B06 | 掘地潜猎 | 刺客 | Burrow/Mole Rat鼹鼠家族 | [外部候选](https://www.meshtint.com/collections/ultimate-packs-cute-series/products/monsters-ultimate-pack-03-cute-series) | 地底出入和突袭；鼠刺客是另一套持械角色，须保持区别 |

## 兽人候选

| ID | 角色称呼草案 | 职业 | 外形依据 | 来源状态 | 仍需处理 |
| --- | --- | --- | --- | --- | --- |
| O01 | 兽人酋长 | 战士 | 兽人头脸、壮硕体型和酋长武器 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/011_Orc_Chieftain/Prefabs/011_orc_chieftain.prefab) | 检查原模型武器和动作依赖 |
| O02 | 狂刃斗士 | 战士 | 兽人狂战士 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/012_Orc_Berserker/Prefabs/Berserker.prefab) | 与酋长区分范围攻击和单体输出 |
| O03 | 兽人步战 | 战士 | 兽人步兵 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/013_Orc_Grunt/Prefabs/013_Orc_Grunt.prefab) | 较低复杂度近战，不能只复制前两者技能 |
| O04 | 猎头者 | 射手 | 兽人弓手 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/015_Orc_HeadHunter/Prefabs/Orc_archer_withBow.prefab) | 源带弓箭装配；检查射击动作 |
| O05 | 荒原巫医 | 术士 | 兽人施法者、法杖 | [本地模型](E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets/Characters/014_Orc_Warlock/Prefabs/Warlock.prefab) | 治疗或吸血能力需单独设计 |
| O06 | 焰牙咒师 | 法师 | 官方预览中的红袍兽人法杖施法者 | [外部候选](https://assetstore.unity.com/packages/3d/characters/toon-rts-units-orcs-78906) | 与本地Warlock换一套头脸、衣装和武器；源动作待获取核对 |

## 授权素材检查补充

本轮继续检查了已授权PELibDemo和AutoClash，不只看当前UnitPackage：Cute Series八家族、Zelda模型与动作、Characters亡灵兽人、两套Polyart怪物、ModelNew、PELibDemo GameAsset角色预制体。ModelNew中确有BoneGuard装配prefab，补充了此前只检查Characters目录时未找到prefab的记录。许多ModelNew、BackupModel、GameAsset Old条目只是同一源模型的游戏装配，不重复计数。

PELibDemo Art/Pixelazia Monsters是2D体系，未纳入本项目3D单位扩充。收藏室Quaternius目录中的Ultimate Monsters仅有目录预览和历史上游配额受限记录，本轮未发现该包本地下载模型，未把它的宣传角色计入已拥有数量。现用KayKit Free内容边界不变。

本地已看Zelda的people.jpg，重甲、法袍、巫帽和人类面容能作为初筛依据；其他新本地模型仍需Unity逐个出图。源模型加游戏prefab不能算两个角色。机器清单保留路径和候选状态，方便后续逐项替换及重算覆盖。

## 外部获取清单

| 外部资源 | 本轮用途 | 查询时价格 | 获取和兼容状态 |
| --- | --- | --- | --- |
| Toon RTS Units Elves | 精灵七种装备与战斗方向 | 官网商店约US$30，地区币种可能不同 | 已收到1.1包；待Unity2022.3导入验证 |
| Toon RTS Units Orcs | 红袍兽人法师一个缺口 | 商店英文页面US$25 | 已收到1.3.1包；待Unity2022.3导入验证 |
| Cute Pro Monsters Pack10 | 章鱼、海龟、鲨鱼、鱼人四个家族 | 作者US$129.99 | 已收到1.0包；Built-in材质需按本项目Roco适配 |
| Cute Monsters Pack03 | 猫、犬、鼹鼠三个家族 | 作者US$121.90 | 已收到v1.0包；仍须Unity导入验证 |
| 单体Fish Man | 可替代鱼人近战选型，不额外增加家族人数 | 作者US$14.90 | 不需重复获取；本轮没有用持刀形态补射手人数 |
| 单体Shark Pirate Humanoid | 不要求三阶段时，可只取步行鲨鱼人 | 作者US$16.90 | 不需重复获取；已收到Pack10，先核对包内鲨鱼装配 |

上述是具体资源候选，不是购买指令或费用预算。用户可提供所需资源；优先比较单体获取和本地替代。若整包已有，不再重复获取单体。当前没有足以直接替代精灵七项和新增海族四项的已授权本地模型，因此不能再把“本地数量很多”当作没有缺口。

备选还查了Infinity PBR的Low Poly Humans Elves Orcs，确有精灵、人类和半兽人，但当前作者要求Unity6且比例偏写实，未加入主表；不把半兽人直接当成目标兽人。高面数写实Orc Pack、2D精灵与圣诞精灵均不适合当前基线，未采用。筛选只用官方商店和原作者资料，没有下载第三方转载包。

## 需要保留的角色与规则

稻草人、花仙、种子植物仍是高价值的非人形储备。暂不归精灵不等于弃用；后续可以讨论自然精怪或造物种族，但新增种族也需要至少6名，不为了三名角色立即增加半成品羁绊。树人、蘑菇等可作为后续同主题候选，须另行审阅。

当前人口7不变，六人羁绊有构筑取舍，九人羁绊仍不可达。角色池增加后要一起重算招募权重与三合一出现频率，避免池子变大却仍要求十波正常升三星。

亡灵仍需规则层待复活状态，最后敌人触发复活不能提前发奖励，最后我方触发也不能提前判负。仅允许一次的重置周期、回血数值和羁绊受益范围仍未定，详见前一份规则分析。

## 后续验收顺序

先比较骑士实物图：现用赤蔷骑士、重甲人类、精灵盾卫和枪骑各一名。随后看精灵装备差异与非人形海族，确认形象后逐个定名和技能。源包已到位，后续逐一提取、导入和验收，未完成前不写成已经接入。

每轮淘汰、替换或改职业后用expanded-roster.json重算各类人数，缺少6名时继续补素材。Unity验收检查竖屏轮廓、同场风格、材质、武器与发射挂点、移动与攻击动作、星级视觉、实际招募和合成。当前本轮仅做盘点、官方图片初筛和文档，未导入新模型、未修改玩法、未构建手机。
