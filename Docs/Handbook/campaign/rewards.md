# 过波与强化

::: info 状态
当前实现
:::

第1～9波发放局内补给，第5波有额外首领金币。第4、8波在小结后选择已有强化，选完进入下一波准备。

## 小结节奏

延迟由WaveVictoryDelayMilliseconds控制，再等实际Timeline收招。小结展示时长由WaveVictoryMilliseconds控制。准确当前值见[金币收支](../generated/economy)。

普通过波自动推进，强化选择仍需要玩家操作。第10波进入胜利结局。

原始记录：[查看来源](/reference/Docs/Design/2026-12-01-wave-upgrade-recruit.md.txt)。

