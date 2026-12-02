# 2026-12-02 AI特效知识库实施记录

用户要求的首版知识库已落地：通过技能编辑器检索中文用途，读取代表观察说明、时间图、限制与准备状态，再迁入选中效果的独立副本。

## 实际覆盖

| 包 | 下载版本 | Prefab条目 |
| --- | --- | ---: |
| Black mage spells | 1.2 | 34 |
| Sword slashes PRO | 3.0 | 35 |
| Epic Toon VFX 4 Fire and Water | 2.0 | 17 |
| Super Magic FX | 1.8 | 1786 |

合计1872条，含变体、道具、掉落/演示候选，不能称1872种独立可用战斗效果。Sword 2.3.3原包保留不重复导入。原包E:/Art/plugins/effects只读；解包、GUID对象备份、逐资产SHA256、隔离Unity工程和图像在E:/Art/effect-library，项目Assets/打包目录之外。项目索引为ArtLibrary/Effects。

123组均已实际查看代表六帧图，写中文特点、用途限制、正向检索词和证据ID。Unstability的stab曾误归突刺，已改整词匹配并归回范围组，124组变123，条目数不变。Super24个原主题单独保留，不把音乐/科技/海滩效果当作普通元素。

316条代表有实看记录；其余共享组知识但待逐项审阅。1871条有图，Litch_FireComet加载失败；全部1872有观察记录。351条有Linear六帧补采，其余1520条有Gamma单帧概览，另1失败。历史组审核基于Gamma图并保留不可变锚点；新Linear图优先显示，不冒充旧审核。水斩/电盾/毒盾3组另有Linear实看补记。

采样0.05/0.15/0.35/0.7/1.4/2.8秒（单帧0.35秒），种子173、30度相机、无Bloom。组件duration/startDelay/模拟空间、包围盒、材质、粒子数已有记录；自然峰值、停止残留、精准前向、战场尺度、Shader确定时间采样和池化未测保留未知。不是完整自然播放或实战验收。

## 使用与质量限制

AI入口现有unity_skill_editor_command的command=effect_library，支持search/detail/groups/prepared_status；在打开技能窗口前分流，不改草稿。人工菜单Little Game/Skills/AI特效知识库与离线query.py读取同份JSON。操作见ArtLibrary/Effects/README.md。

用途明确区分掉落光柱/攻击束、起手/波体、贴地旋涡/空中点串、治疗符号/普通圣光。禁用情形不作为正向关键词。35条道具/掉落参考默认排除；4条预览阻塞、128条待适配降级，其中123条缺源呈现脚本。单帧空白不自动判源损坏；BeamEmitter/ParticleHandler/Rotator依赖尚须适配。

prepare_effect.py默认规划依赖闭包，--apply写独立副本；脚本/未知引用拒绝迁入，不覆盖不同内容。只处理已知材质AssetVersion记账子资产，不无条件删行为/换Unlit。Super12处meta冲突只修观察副本GUID声明，采用包内身份，不猜测重定向另一分支GUID。原始冲突与报告保留。

## 真实编辑器试样

Water Sword Slash稳定ID toon-fire-water-2.0/a0ea55d783750cb4ca06c668209bf7ce，运行逻辑名fx_library_water_sword_slash。18个依赖资产迁入独立目录，根Prefab在Assets/Package_Effect/Low/Base；8粒子系统，0缺脚本/碰撞体/刚体，无编辑库依赖。主要保留Shader Graph；有一个原Default-Particle Legacy材质，当前supported不等于全面URP/手机验收。

真实骑士盾锋缓冲临时试用Root偏移(0,0.08,0.2)、独立缩放0.15、DontFollow、保留原旋转/缩放并叠阵营朝向；TeamA/B在0.55秒截图，前后跳转0.31/0.34/0.55/0.1/0.55/1.3秒。证明资源解析、采样粒子与双阵营外观；Shader在HitStop冻结、完整停止回收、实战池化仍待验。低矮水环不是向前海浪，参数仅用于此试样。

证据Reports/Art/20261202-effect-library，参数回写editorRecipe/editorProof。随后恢复原knight_shield_strike，dirty=false、原fx_shield_bash保留，关闭技能窗口并恢复Combat/GameView540×960，没有保存骑士水系技能。

## 验证与边界

1872唯一身份、123组完整唯一覆盖及审核锚点、预览路径、24来源主题、中英文检索、禁用词不误匹配、缺脚本降级纳入verify_catalog。GUID修复2项测试通过。实际MCP“治疗 加号”“水系 环斩”和prepared_status可读。

最终主工程未Play、未编译、最近编译成功、Console Error0、Combat未脏，技能窗口关闭、GameView540×960。没有改正常招募、单位技能CSV、角色挂点或现有技能文件；无手机构建/采购/提交推送。首版可用于后续42席技能制作，每次选用仍须做具体动作/轨道、挂点、生命周期和实战验证。

收尾再次核对4原包SHA256均未变；docs:build通过36页检查与构建。已打开AI特效知识库窗口供查看，技能时间轴窗口仍关闭。最终检索/Console/场景证据见Reports/Art/20261202-effect-library/final-library-checks.json。
