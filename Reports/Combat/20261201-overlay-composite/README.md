# 战斗 HUD Overlay 与 Gamma 半透明混合

2026-12-01。用户要求参考旧 Demo，使用 UGUI Overlay 分离场景 Render Scale，并处理半透明颜色。项目维持 URP Linear，战斗根 Canvas 用 Screen Space - Overlay。触摸和 MCP 坐标使用 Overlay 对应的屏幕坐标。3D 拖拽模型在只用于拖拽的透明纹理里渲染，再通过 Overlay 层显示在战斗栏之上，落点剪影继续位于 3D 战场。

原生 Overlay 的 HUD 在两档 Render Scale 下保持屏幕分辨率，但默认仍做 Linear 混合。参考已登记的 Demo 原理，在已注册战斗相机的全屏 SDR 输出阶段建立屏幕尺寸的 UNorm 颜色缓冲。现有场景最终 Blit 或最终后处理把 RGB 编码到缓冲，UGUI 在相同缓冲里按 Gamma RGB 做 Alpha 混合，最后按后备缓冲的 sRGB 行为输出。透明度通道和 UGUI 层级保留。其他相机及不符合条件的输出走原路径。没有切换项目色彩空间，没有迁入 FairyGUI Stage 相机方案。

| GameView | 场景 Render Scale | 实际场景颜色目标 | 50% 白色叠黑色战场及黑色 UGUI |
| --- | --- | --- | --- |
| 540×960 | 1.0 | 540×960 | 原生 188，Gamma 128 |
| 540×960 | 0.75 | 405×720 | 原生 188，Gamma 128 |

数值为 8 位截图逐像素 RGB，三个通道相等。黑色 0、白色 255。在同一模式的两档 Render Scale 间，实拍顶部信息面板中包含文字、边框和进度线的 492×122 区域逐像素一致。表中的具体像素与运行配置见 native.json、gamma.json，取样脚本见 Tools/Preparation/verify_overlay_composite.py。

- gamma-recruit-at-075.png、native-recruit-at-075.png 展示真实招募弹窗的视觉对照。战场装饰在不同采帧时间移动，像素混合结论来自固定黑白块。
- gamma-drag-over-reserve.png 显示拖拽模型覆盖候补栏。已验证取消恢复阵容、购买、真实触摸开战、第一波自然结束并弹出第二波招募，均在 Render Scale 0.75 执行。
- MCP little-game.combat 3.3.0。get_view.rendering 返回实际 Canvas 模式、场景颜色目标尺寸、Gamma 混合及拖拽层状态。overlay_probe 仅做编辑器对照，退出 Play 自动恢复临时渲染设置。
- 本轮实测平台是 Windows Unity Editor SDR。尚未制作 Android 包或验证移动硬件的色彩和合成开销。

最终回归以 540×960、1080×1920、540×1200 三种 Unity GameView 尺寸完成，HUD 161 项通过，Console Error 和 Exception 均为 0。退出 Play，测试 Render Scale 恢复 1.0。
