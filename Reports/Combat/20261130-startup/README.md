# 开局修正：空军团、1金币、招募弹窗

2026-11-30 用户更正起始金币为1（覆盖此前10金币基线及同轮口误2金币）。

原因：BattleApplication 构造时自动读取 LocalRunStore，上次Unity验收保存的军团和波次被无提示恢复，导致Play时已有英雄。配置 InitialGold 同时仍为10。

默认启动现在创建新远征，不自动恢复检查点；BattleApplication 的 resumeSavedRun 参数默认false，现有BattleModule使用默认新局。保留显式恢复能力和存档格式，不通过删除用户文件修复。规则配表 InitialGold=1，首组仍有售价1金币的骑士，首组免刷新费；购买前场上和候补均为空，招募弹窗自动打开。购买首名后才自动上场并扣至0金币。正常restart也读取同一配表。

MCP get_definitions.rules补充startup和initialGold，正常restart/buy_recruit/get_state继承共用配置，无需新增玩法入口或重启服务。

Unity编译通过。未调用restart替代启动：直接Play检查空场/1金币/弹窗，用pointer购买骑士后退出保存，再次直接Play，仍为空场空候补/1金币/招募弹窗。Console Error和Exception各0，截图已查看。细节见validation.json和01-first-play.png、02-second-play.png。

dotnet run --project Tools/CombatTests/CombatTests.csproj通过26项规则检查，含1金币买首名后0余额不能透支、保存恢复、人口、满候补、升星和三种子远征结局；三种子均到第10波Won，使用导航桩，不能作为Unity十波或平衡结论。输出副本domain-tests.json。

未构建或安装手机；旧招募截图的10金币属于历史版本，以本次基线为准。
