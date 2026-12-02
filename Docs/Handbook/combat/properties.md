# 属性与伤害

::: info 状态
当前实现
:::

UnitPropertyControl统一管理单位属性，敌我共用战斗规则。单位基础数据来自units.csv，星级缩放等调校数据来自tuning.csv。

## 查阅入口

[单位属性](/reference/tables/units.csv)包含HP、攻击、护甲、魔抗、攻速、移速、射程、半径与技能。

[调校表](/reference/tables/tuning.csv)当前二星缩放1.75、三星2.85。精确属性应用与伤害公式需结合规则实现核对，不能把缩放当成所有属性一律乘同一值。

## 统计

伤害面板记录护盾吸收后实际扣血，归属对应英雄。支持本波和本局切换，下一波清本波，重开清本局。

原始记录：[查看来源](/reference/Docs/Design/2026-11-27-hero-rework-decisions.md.txt)。

