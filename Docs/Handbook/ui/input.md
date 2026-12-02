# 交互与适配

::: info 状态
当前实现，手机验证范围另记
:::

战斗HUD使用Screen Space Overlay，3D保持Linear，UI采用原生尺寸UNorm目标进行Gamma混合。

## 触控规则

圆形入口开关招募，展开/收回动画以入口为起点。招募底栏常驻，弹窗保持半透明。点击羁绊显示提示，点击外部关闭。

准备期可拖动布阵；交战中仍能开招募消费。尺寸适配按实际安全区验证。

## 证据

2026-12-01 HUD有多种竖屏Unity截图。手机最新验收和Editor结果需分别标注，不把Editor像素对比写成Android已通过。

原始记录：[查看来源](/reference/Docs/Design/2026-12-01-hud-artwork-comparison.md.txt)。

