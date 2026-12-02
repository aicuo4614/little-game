# 增益与状态

::: info 状态
当前实现
:::

BattleBuffControl管理战斗级增益，UnitBuffControl管理单位增益，UnitStatusControl管理眩晕、冻结、沉默等状态。状态类型使用枚举。

## 波间重置

临时状态、增益、护盾和普攻/技能冷却在过波重置，法力归零，生命保留。

新增技能需要说明目标、持续时间、叠加规则、移除条件和状态冲突，再通过正常战斗验证。控制状态需要让移动、施法和表现得到一致结果。

原始记录：[查看来源](/reference/Docs/Design/2026-11-27-hero-rework-decisions.md.txt)。

