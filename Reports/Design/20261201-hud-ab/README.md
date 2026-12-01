# HUD双方案Unity实测对比

2026-12-01。参考：../20261201-hud-style/hud-style-v2-concept.png。用户要求现有授权素材和生图能力两种方案都实际试用，比较接近程度。

**结论：B（Generated，生图面板部件＋真实UGUI与原有图标）更接近参考，已设为当前默认。** A仍可通过MCP切换对照。没有宣称像素级完美还原，也没有虚构相似度百分比。

| 观察点 | A：AssetKit | B：Generated |
|---|---|---|
| 暖棕托盘 | 现有棕色按钮素材九宫格拉伸，渐变较平 | 定制棕色表面与金属切角，光泽/层次更接近概念 |
| 候补槽 | 同套按钮压暗，轮廓硬 | 单独生成凹陷槽，斜面和内阴影更接近概念 |
| 顶部/招募/伤害边框 | 现有细线金框 | 独立透明中心金属框，保持底层透明；窄控件适配密度 |
| 中文、数值、头像、星级、HP | 正式运行数据与原生UI | 同左，没有烘焙到图片 |
| 布局、操作、经济、战斗 | 同一套实现 | 同一套实现 |

## 实际截图

- AssetKit-Portrait.png / Generated-Portrait.png：540×960同局同阵容准备界面，招募收起。
- AssetKit-Portrait-open.png / Generated-Portrait-open.png：相同卡排与余额，招募展开。
- 两种方案各有HighResolution（1080×1920）和Tall（540×1200）收起/展开图片，用于实际GameView九宫格、文字、正圆比例和输入检查。
- AssetKit-synergy.png / Generated-synergy.png：长按人类羁绊的实际提示。
- Generated-fighting.png / Generated-next-wave.png：正常pointer开战和自然过波后自动招募。

环境装饰会随实时时间运动，因此不同帧的树/遗迹局部位置可能有变化；对比使用的规则状态、军团、金币和卡排已检查一致。不是把环境运动误记为界面切换修改玩法。

## 生成方法与最终文件

使用内置image_gen（无CLI调用），参考已认可的概念图，每个不同部件分别调用一次。原始PNG保留且复制入工程，未用程序重绘或抠图；Unity只设置Sprite导入九宫格边距和像素密度。生成部件：

- E:/Project/little-game/Assets/LittleGame/Resources/CombatUI/GenBronze.png：暖棕铜金托盘/人口底板；完整提示词bronze-panel-prompt.txt。
- E:/Project/little-game/Assets/LittleGame/Resources/CombatUI/GenFrame.png：中心alpha=0的透明金属框；完整提示词transparent-frame-prompt.txt。半透明填色由独立UGUI Image控制alpha0.42，框不被一起压暗。
- E:/Project/little-game/Assets/LittleGame/Resources/CombatUI/GenSlot.png：空白凹陷槽位；完整提示词inset-slot-prompt.txt。

来源和SHA256见artwork-sources.json。A新增引用KitBronze/KitFrame/MoneyBag来自已授权PELibDemo同套Fantasy RPG，外部源只读。B仍沿用既有红色战旗、圆形招募和头像图标；它不是“每个像素都由AI生成”的假截图。

## 验证与边界

- 确认本工程E:/Project/little-game、Combat场景；Unity编译成功并实际Play。
- Tools/Preparation/verify_hud_artwork.py：113项检查，结果与实际状态见unity-ab-checks.json。由1金币空军团正常招募起步，第一波自然胜利后用所得金币购买不同人类与一名候补，再正常刷新生成对比卡排，无单位/金币/伤害注入。
- 两方案切换状态不变；长按/取消；pointer拖回候补、拖动取消、双击上阵；真实按钮开战；第二波自然结束自动打开第三波招募。
- 540×960、1080×1920、540×1200分别检查实际尺寸、正圆按钮、文本实际生成字符数、按钮完整位于屏幕内与开合输入；结束恢复540×960。
- MCP实时扩展little-game.combat 3.2.0；set_hud_artwork与set_hud_preview均为视觉/编辑器诊断，不是玩法调试。状态schema9继续兼容。静态服务工具说明源码已同步并编译通过，0错误、2项既有警告；当前运行服务不需重启即可使用实时扩展操作。
- 本轮没有构建、安装或验收手机，没有真机性能或包体结论。模型/头像继续使用真实工程资源，与生成概念的插画细节不完全相同。生图部件在不同尺寸下可用，不等于完整画面已经逐像素还原。

实现说明：Docs/Design/2026-12-01-hud-artwork-comparison.md。原始基线提交bf6ae13e已按此前要求推送；本轮方案与实现为其后的新改动。

最终复查：人口底部说明已上移，未与下沿金边重叠；Console Error/Exception均0；预览已恢复540×960，Play已退出。最后一次verify_hud_artwork.py结果HUD_AB_PASS 113。
