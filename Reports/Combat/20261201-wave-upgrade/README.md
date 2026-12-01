# 2026-12-01 胜利流程、升星、羁绊与圆形招募

已完成代码、配表、实时MCP契约和规则/Unity验收。本轮没有构建、安装或验证手机。

## 实现

- economy.csv / WaveVictoryMilliseconds=1800：普通波胜利小结停留后自动准备下一波并弹出招募。第4/8波仍选择强化，选择后直接进入下一波。删除继续按钮，MCP兼容NextWave不能提前跳过计时。最终十波胜利停留结局。
- 招募以场上+候补凑三名存活同名同星，先合成再检查候补容量，优先场上宿主及原站位；宿主HP不增加，支持候补原地和连锁升星。满候补且无法合成仍拒绝并保留金币/卡片。
- 半透明招募底衬alpha0.42，外层黑罩alpha0.14。候补和底栏常驻。
- 长按羁绊0.32秒展示各档真实效果；人类2/4攻击+9%、4/4攻击+18%，达到档位金色高亮、其余置灰；只计上阵不同英雄，同一羁绊实际取最高档。松手、移动、取消、多指输入正常收起。
- 新圆形入口位于安全区域(0.90,0.365)，宽度0.14、按屏幕比例维持正圆；金边圆框来自已授权PELibDemo，复用Helmet图标。原整条入口删除。弹窗打开0.32秒从按钮缩放移出，关闭0.24秒收回；支持中途反向，按钮外角不误触，开关不扣金币、不刷新。
- MCP扩展3.1.0，状态schema9增量兼容；get_state.waveVictory、get_view.victory/floatingTip/recruitment.entry/transition可观测。说明源码已同步，静态工具服务编译0错误、2项既有警告；不重启正在使用的服务，实时扩展已加载3.1.0。存档仍v7，显式恢复波后检查点会重新完整展示小结时长。

## 验证

- `dotnet run --project Tools/CombatTests/CombatTests.csproj`：33项检查通过，包括满人口混合升星、满人口+满候补的候补原地升星、无法升星时购买原子拒绝、连锁三星、保留生命和宿主位置、胜利计时、奖励后自动推进。三个导航桩远征seed173/7/91均Won；这是规则测试，不代表Unity或手机性能。
- Unity：确认工程E:/Project/little-game、Combat场景；编译成功、真实Play。`verify_wave_feedback.py`由1金币空军团开始，使用共用pointer购买首名、长按/松手/取消羁绊、正常第一波自然结束，记录胜利页并等待自动第二波招募。
- Unity正常继续十波Won，自动推进，4/8波正常奖励，未注入单位/金币/伤害；诊断倍速2，七次自然招募自动升星（Skeleton_Rogue、Mage、Ranger、Knight、Mage、Skeleton_Mage、Rogue）。详情unity-campaign.json；不作平衡或手机性能结论。
- Unity通过正常第二波购买和部署凑两名不同人类，实际截图确认2/4高亮、4/4置灰。
- `verify_recruit_circle.py`验证实际pointer开/关、正圆尺寸、圆形外角不命中、展开/收回中间缩放和位移、动画反向、经济卡排状态不变。circle-animation.json有中间采样。最终Console Error与Exception均0，退出Play。

## 图片

- 03-wave-victory.png：实际胜利小结。
- 05-synergy-active.png：实际人类2/4高亮、4/4未达成，含最新圆形入口。
- 06-circle-open.png：半透明招募与圆形入口。
- 07-circle-closed.png：收起后右侧圆形入口位置。

完整决定见 Docs/Design/2026-12-01-wave-upgrade-recruit.md；素材路径与哈希见recruit-circle-source.json。

## 追加：游戏式开战按钮

用户继续要求替换蓝色开战按钮。已迁入同套红色卷边战旗BattleBanner和交叉双剑BattleSwords，金色阴影标题与上阵副标题，空军团/交战暗态，沿用共用pointer按压0.96缩放。未修改开战规则，MCP继续使用相同StartWave；get_view新增startButton样式、ready、标题及titleVisibleCharacters。

`verify_battle_banner.py`最终通过：空军团暗态、正常购买首名后ready与标题至少4个可见字符、pointer按下/取消不出战、重新按下/松手真正开战、正常第一波自然结束并自动打开第二波招募。截图08～11-banner与battle-button-checks.json。之后重新通过圆形开合和长按人类2/4截图检查；最终Console Error/Exception均0，退出Play。03胜利图和十波campaign为先前阶段，05/06/07/08～11图已包含最新按钮。没有手机验证。
