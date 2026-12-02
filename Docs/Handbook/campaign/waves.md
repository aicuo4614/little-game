# 波次与出怪

::: info 状态
当前实现
:::

每波由多个批次组成。第一批开战即出，后续批次在配置的随机间隔后出现。全部批次出完并清敌才可过波。

## 配表字段

`spawns.csv` 每行含 wave、batch、minDelay、maxDelay、monster、star、count、lane。同批多行共享一个批次。

第一波第一批1只Grunt，第二批间隔2.2～3.2秒出现1只Runner。第5波单个一星Giant，第10波单个二星Giant。

[下载出怪配表](/reference/tables/spawns.csv) · [波次标记](/reference/tables/stage.csv)

原始记录：[查看来源](/reference/Docs/Design/2026-11-27-hero-rework-decisions.md.txt)。

