# 波后生命、候补升星与敌人受击验收

日期：2026-11-30。平台：Unity Editor 2022.3.62f3c1，工程 E:/Project/little-game，Combat 场景、端口3833。未构建或安装手机包，不属于真机验收。经济、装备和新转盘中奖线仍在讨论，本轮未实现。

## 实现

- 波后保留存活英雄剩余HP，阵亡英雄离队并释放人口，伤害统计保留；临时状态/增益/护盾、法力与普攻/技能冷却重置，重建常驻技能和羁绊。
- 修复推进、开战、招募、布阵及合成入口的免费回血。升星保留宿主绝对HP。存档v6保存HP并校验无效值；v1～5缺少HP，只能兼容为旧行为初始化，无法还原历史伤势。战中退出仍使用战前检查点重打本波。
- 自动升星仅作用于场上三个存活同名同星英雄，候补满不能用直接合成清空间。候补按场上加候补数量提示“可升星”，最高三星无提示；兼容merge指令同样检查部署，不能绕过玩家规则。
- 敌人受击动画在实战Timeline的CanPlayHit统一拦截；控制/死亡按规则继续，命中飘字和材质闪白继续。每个活动Timeline的suppressedEnemyHitAnimations可观察实际拦截。
- 战斗扩展2.4.2保留schema8兼容，新增waveRecovery与units.alive；get_definitions公开升星范围及恢复/受击规则，更新spin/merge/next_wave说明。Server~薄工具说明源码同步；本轮未重启MCP服务进程，已经加载的静态工具描述需服务重启后更新，实时extension_catalog返回当前2.4.2契约。

## 验证

- `dotnet run --project Tools/CombatTests`：117项检查通过。纯规则使用导航桩，三个种子173/7/91均跑到第10波Won，不能替代Unity导航验证。输出 `domain-tests.json`。删除了旧“波后必须满血”的断言，并把旧自动策略必胜要求改为可正常结局及记录实际结果，不以测试策略作为平衡标准。
- `dotnet run --project Tools/CombatTests -- --wave-recovery`：8项针对性检查通过，覆盖残血/阵亡、状态护盾冷却、推进、招募/布阵、存档、开战及旧档兼容/无效HP；隔离结算测试调用私有FinishWave，不宣称为正常战斗。
- `python -X utf8 Tools/Preparation/verify_wave_recovery.py`：Unity正常招募、部署和战斗完整10波Won，414次表现采样，20个实际敌人受击动画拦截样本，采到候补提示。无调试刷兵/改数值。正常波间及开战比较HP不增加，记录见 `unity-normal-play.json`。骑士从第一波360逐步受伤，第二波353、第五波258、第九波116，最终阵亡离队；第10波结束存活5名英雄。
- 首轮画面因Game窗口自由比例被压扁，不能作为竖屏UI验收。设置Set Portrait Preview后，以正常流程重放到第6波补拍540×960，记录 `visual-qa-state.json`，已逐图检查 `wave-result.png` 和 `reserve-upgrade-hint.png`：波后文案正确，候补骑士有可升星小标，场上两名同名骑士仍为一星。
- `python -X utf8 Tools/Preparation/verify_wave_recovery.py --resume-upgrade`：恢复第6波准备存档，通过玩家共用pointer双击候补骑士，第三名上场触发自动二星，英雄ID1保留258HP，两名供体消耗。记录 `pointer-upgrade.json` 和 `pointer-deploy-upgraded.png`。
- Unity脚本编译成功，读取Console Error及Exception均为0。完成后退出Play。

## 边界

金币、品质、按人口出率、装备、英雄头像轮盘、中横排唯一中奖线、减速演出与禁连点均未在本轮改入玩法；讨论见 `Docs/Design/2026-11-30-economy-and-recruit-review.md`。当前运行仍是职业十字中奖转盘。保留原工程已有改动，不提交、不推送。
