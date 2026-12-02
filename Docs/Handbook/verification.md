# 验证与技术索引

::: info 状态
维护入口
:::

设计页用于理解玩法，验收报告记录实际完成范围。源文档可下载逐项复核。

## 最新技能证据

[骑士技能校准](/reference/Docs/Design/2026-12-02-knight-skill-calibration.md.txt)记录普攻、盾锋、正常前三波与未验证事项。

## 技术资料

[架构](/reference/Docs/Combat-Architecture.md.txt)、[框架迁移](/reference/Docs/Framework-Migration.md.txt)、[MCP历史接口记录](/reference/Docs/Combat-MCP.md.txt)。这些长文包含历史段落，应结合最新模块状态阅读。

## 常用检查

`dotnet run --project Tools/CombatTests/CombatTests.csproj`检查规则。Unity真实购买、部署、升星与技能闭环另做正常流程验证。文档改动执行[文档工作流](./workflow)。
