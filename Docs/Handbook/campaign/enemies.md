# 敌人与首领

::: info 状态
当前实现
:::

当前敌人包含狼人、疾行狼、重甲寄居蟹、向日葵妖精和石甲巨像。怪物分普通、精英和Boss。

## 配置入口

`units.csv`记录HP、攻击、护甲、魔抗、攻速、移速、射程、体型和技能。`spawns.csv`决定具体波次、批次、星级与数量。

敌人不播放普通受击动作。首关敌方羁绊关闭。模型、技能预览及完整关卡验证需要分别核对。

[单位配表](/reference/tables/units.csv)

原始记录：[查看来源](/reference/Docs/Design/2026-11-27-hero-rework-decisions.md.txt)。

