# 第一批角色实际渲染与取舍

日期：2026-12-01。本文可直接修改，角色去留、名字、职业和数值仍按逐个讨论确定。

后续进展：已扩展为22个新包形态及已有射手补位对照，最新逐角色实图和升星计数方案见[升星与角色审阅](2026-12-01-star-appearance-and-roster-review.md)。本文保留第一批七个试样的记录；trials.json与来源清单已更新至最新批次。

## 本轮结果

七个隔离试样已导入Unity，沿用项目MobilePipeline、URP14和Linear，使用Roco角色光照及既有描边Feature。每名采样待机、移动和攻击/施法，共21张图；另有骑士方向对照。它们是独立场景的Unity Game类型相机渲染，便于查看细节，不是角色已加入商店后的实战截图。没有修改43名草案的羁绊或费用。

来源提取只包含所需105个资产及其meta，共210个文件、约138MiB；四个原始包只读。保留各模型原有Humanoid/Generic类型，没有套用旧导入器统一强转Generic。精灵和兽人源Prefab没有绑定动作控制器，已为试样连接包内对应待机、移动和攻击。导航继续由项目规则控制，不使用素材Root Motion驱动实战。

## 骑士方向的实际对照

从左到右：现有赤蔷骑士、新精灵重甲步行盾卫、新精灵重甲骑乘。

![骑士方向Unity对照](../../Reports/Design/20261201-unit-roster/unity/knight-comparison.png)

| 方向 | 我的判断，供修改 | 尚待取舍 |
| --- | --- | --- |
| 现有赤蔷骑士 | 大头、小体型，辨识简单，延续当前KayKit风格 | 与新RTS系列的身材比例不一致；不能只换Shader就当风格完全统一 |
| 精灵步行盾卫 | 盾、重甲与持剑轮廓明确，适合作为精灵骑士候选 | 实际为精灵外观，不改成人类凑人数；名称与技能另议 |
| 精灵重甲骑乘 | 最接近用户提出的盾枪骑乘方向，轮廓醒目 | 试样高1.95，步行单位高1.3；仍需在实际阵列检查遮挡、武器长度、碰撞半径及血条位置 |

不默认用新模型替换赤蔷骑士，也不据此决定全体美术。盾卫与骑乘若最终作为两个身份，需要技能和定位确实不同；同一身份换坐骑或升星不重复计数。

## 其他实际试样

| 试样 | 外形与用途判断 | 当前不足 |
| --- | --- | --- |
| WoodELF Archer | 弓、箭袋与绿袍支持精灵射手方向 | 手部、弓弦、箭矢出手挂点与实战命中帧未调校 |
| ORC Shaman | 绿皮、獠牙、红袍和骷髅法杖支持兽人施法者 | 法师还是术士取决于技能，不能只看法杖就定案 |
| Fish Merman | 鱼人及三叉戟明确；已采样Trident Projectile Attack | 可考虑海族投掷射手；尚无实际弹体、收回武器和命中时序验收 |
| Cat Bolt | 非人形猫兽、电系晶刺，可支持野兽法系方向 | 深色身体在当前光照下细节偏暗，需做单角色亮度与竖屏可读性调整 |
| Octopus King Sample01 | 王冠章鱼支持海族法系方向，提供非人形差异 | 这套实际可见部件只有身体和王冠，不需要Cutout；其他表情/透明配件另验 |

![精灵弓手攻击采样](../../Reports/Design/20261201-unit-roster/unity/ElfArcher-attack.png)

![兽人萨满待机](../../Reports/Design/20261201-unit-roster/unity/OrcShaman-idle.png)

![鱼人投掷动作采样](../../Reports/Design/20261201-unit-roster/unity/FishMerman-attack.png)

![猫兽施法采样](../../Reports/Design/20261201-unit-roster/unity/CatBolt-attack.png)

![章鱼待机](../../Reports/Design/20261201-unit-roster/unity/OctopusFace-idle.png)

## Demo的Cutout怎么处理

Demo美术工程实际找到的是`Assets/Art/Shaders/Scene/Cutout.shader`，Shader名为`Scene/Cutout`，服务场景的透明裁切材质。Roco共享文件注释提到Cutout，但这次在该美术工程Assets中没有找到独立的Roco角色Cutout实现，不能把注释当作已有可用角色Shader。

项目增加`Roco/CharacterCutout`：复用现有Roco光照，不直接拿场景Shader替代角色主体。Alpha裁切同时覆盖Forward、ShadowCaster、DepthOnly、DepthNormals，使用贴图Alpha乘材质Alpha与Cutoff比较；保留UV缩放偏移，支持双面，裁切面片不做反向外壳描边。不透明身体继续使用Roco/Character。半透明玻璃和粒子不等于Cutout，后续单独处理。

GPU直接Pass像素检查17项通过：四个Pass各检查全保留、半裁切、全裁切、材质Alpha叠乘，另有旧不透明Shader对照。设备和像素证据见`Reports/Design/20261201-unit-roster/unity/cutout-probe.json`。这是Editor图形后端检查，尚未验证手机。

## 验收记录与边界

- Roco/Character与Roco/CharacterCutout均支持当前Editor管线，无Shader编译错误；两者均记录到原共享光照函数的潜在未初始化变量编译警告，本轮未改该光照函数。
- 七名均完成三类动作静态时间采样，已记录实际选用Clip；动作持续播放、转身、受控/死亡、所有方向的穿插、完整绑点和Timeline仍待逐个验收。
- 为实际覆盖项目描边，隔离渲染相机设为Game类型；项目描边Feature本来会跳过Preview类型相机。
- 正常玩法回归：1金币空场开局，购买首名自动上场，经共用BattleApplication规则开战，第一波自然完成并自动到第二波准备；Error/Exception/Assert/Warning均0。未通过调伤害或跳波完成测试。
- GameView恢复540×960，正常招募界面截图保存在`unity/regression-portrait.png`，Unity最终退出Play、Combat场景未脏。
- 七名试样不在正常招募池，未新增战斗逻辑/技能配表，未构建或安装手机；不能宣称43名已可运行。

复现入口：`Little Game/Characters/Build Expansion Render Trials`，以及`Little Game/Characters/Validate Character Cutout`。MCP可通过`unity_run_menu_item`调用相同入口；本轮后半程均使用MCP，无需Computer Use。

下一步按“逐个角色”的方式确定外形、身份、名字和职业，再做绑定、普攻与三技能、属性及费用；每次角色去留都重新统计每族每职至少6名的覆盖。受益范围、羁绊档位与数值仍按设计讨论，不在美术接入时自行确定。
