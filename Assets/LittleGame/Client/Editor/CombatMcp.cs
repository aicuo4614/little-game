using System;
using System.IO;
using System.Linq;
using LittleGame.Combat;
using Newtonsoft.Json.Linq;
using KabuUnityMcp.Editor.Extensions;
using UnityEditor;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    /// <summary>扩展只作协议适配，不另写招募、伤害、培养或胜负规则。</summary>
    [InitializeOnLoad]
    public sealed class CombatMcp : IMcpExtension
    {
        private static readonly CombatMcp instance = new CombatMcp();
        static CombatMcp() { McpExtensionRegistry.Register(instance); AssemblyReloadEvents.beforeAssemblyReload += () => McpExtensionRegistry.Unregister(instance); }
        public string Id => "little-game.combat";
        public string Version => "3.4.1";
        public string Description => "符阵军团英雄配表、羁绊、法力技能、NavMeshAgent战斗和第一关十波；所有操作调用玩家共用规则。";
        public string UnavailableReason => !Application.isPlaying || ClientBootstrap.Current == null ? "打开 Little Game/Combat/Open Combat 并进入Play" : null;
        private static JObject Schema(string properties = "", string required = "") => JObject.Parse("{'type':'object','properties':{" + properties + "},'required':[" + required + "],'additionalProperties':false}");
        private const string Unit = "'unitId':{'type':'integer','minimum':1}";
        private const string Lane = "'lane':{'type':'integer','minimum':0,'maximum':2}";
        public McpExtensionOperation[] Operations => new[]
        {
            new McpExtensionOperation("get_state", "读取横向远征阶段、白色布阵框边界、归队状态、推进里程、存活军团、狂暴状态、人口上限与经验、招募次数/保底/十字中奖线、军团/敌人(含homeX/homeZ/facingYaw/turnSpeed/moveSpeed/canMerge)、技能实例(impactAt/timingMode/projectileSpeed)、每单位法力/星级技能/独立冷却/状态/属性、羁绊、出怪小波、伤害统计（按英雄归属、本波及整局实际扣血）、首领预警、胜负与事件", true, Schema()),
            new McpExtensionOperation("get_view", "读取rendering中的Canvas模式、场景Render Scale及拖拽覆盖层，artwork素材方案/来源/实测切片边界/文字与运行色彩空间、右侧圆形招募入口及展开/收回动画坐标/缩放、胜利倒计时、点击羁绊浮动提示状态、UI主题/缺失素材、招募底衬样式/透明度/位置与常驻底栏、全局悬浮Tip(红/金)、候补拖回热区、按钮坐标与宽高、单位/阵位坐标、固定朝向机位模式、实际基础偏航(cameraYaw)、相机X及前移边界、道路入口、单位模型、equipment手持装备、normalizationBodyHeight身体归一高度/跳过装备数与modelScale、动作/播放时间、技能时间轴统计与active.visualImpactAt、材质Shader支持及无限横向滚动场景状态；坐标左下原点0到1", true, Schema()),
            new McpExtensionOperation("set_hud_artwork", "视觉比较：AssetKit使用已授权素材，Generated使用生图独立九宫格部件；只重建表现，不改金币、卡排、随机数、布阵、阶段或存档，get_view.artwork返回来源和布局", false, Schema("'mode':{'type':'string','enum':['AssetKit','Generated']}", "'mode'")),
            new McpExtensionOperation("overlay_probe", "仅编辑器：切换黑白半透明采样块、Gamma对照或临时场景Render Scale，退出Play自动恢复", false, Schema("'swatches':{'type':'boolean'},'gamma':{'type':'boolean'},'scale':{'type':'number','enum':[0.75,1]}")),
            new McpExtensionOperation("set_hud_preview", "仅Unity编辑器布局验收：Portrait=540x960、HighResolution=1080x1920、Tall=540x1200；修改GameView尺寸，不改变玩法状态，验收后恢复Portrait", false, Schema("'size':{'type':'string','enum':['Portrait','HighResolution','Tall']}", "'size'")),
            new McpExtensionOperation("get_navigation", "只读查询原生NavMesh路径、阻挡原因、FSM目标、实际速度和导航适配层累计CPU耗时；unitId可选，不推进时间", true, Schema(Unit)),
            new McpExtensionOperation("get_events", "读取sequence之后的实际规则事件；重复轮询不推进时间。缓存保留最近600条，返回oldestSequence供识别缺口", true, Schema("'after':{'type':'integer','minimum':0}")),
            new McpExtensionOperation("get_definitions", "查看英雄、怪物、招募池、羁绊、波次表和规则版本；不改变状态", true, Schema()),
            new McpExtensionOperation("restart", "玩家重开同样调用，清空本局；seed为可复现随机种子，默认173", false, Schema("'seed':{'type':'integer'}")),
            new McpExtensionOperation("refresh_recruitment", "远征进行中随时花金币刷新3张独立英雄卡；每格都有英雄、没有三同/空转。揭晓期间拒绝重复刷新和购买，援军令每波额外1次免费刷新", false, Schema()),
            new McpExtensionOperation("buy_recruit", "按slot(0..2)卡面价格购买，直接进入候补；场上和候补都空时首名自动上场。先跨场上/候补自动三合一，优先保留场上宿主，再检查候补容量；可连续升星，满人口不阻挡合成。拒绝售出、金币不足、无法合成的满候补和揭晓中", false, Schema("'slot':{'type':'integer','minimum':0,'maximum':2}", "'slot'")),
            new McpExtensionOperation("buy_population_experience", "远征进行中随时花4金币买4人口经验（实际按配表）；自然经验与购买共用升级逻辑，圆环返回进度，本关封顶", false, Schema()),
            new McpExtensionOperation("set_recruitment_open", "右侧圆形入口展开/收回招募弹窗，动画从按钮位置出入；仅表现操作，开关不扣钱、不重抽、不推进波次；准备阶段自动首次弹出，遮罩和动画状态见get_view.recruitment", false, Schema("'open':{'type':'boolean'}", "'open'")),
            new McpExtensionOperation("deploy", "在整体白色布阵框内自由部署或替换单位；传世界坐标 x/z 时超出白框自动夹紧到最近合法点 A；也支持参考 lane/row(0..2)；准备阶段限定，受配表人口上限和人口经验约束", false, Schema(Unit + "," + Lane + ",'row':{'type':'integer','minimum':0,'maximum':2},'x':{'type':'number'},'z':{'type':'number'}", "'unitId'")),
            new McpExtensionOperation("recall", "召回候补（玩家通过将场上单位拖入候补区触发）；至少保留一名上阵、候补容量6", false, Schema(Unit, "'unitId'")),
            new McpExtensionOperation("recycle", "遣散候补，不能直接删除上阵兵；仅用于处理容量，无材料收益", false, Schema(Unit, "'unitId'")),
            new McpExtensionOperation("merge", "兼容合成请求：场上与候补的三个存活同名同星英雄合成；优先保留场上宿主，自动连续合成，最高3星", false, Schema(Unit + ",'otherId':{'type':'integer','minimum':1},'thirdId':{'type':'integer','minimum':1}", "'unitId','otherId','thirdId'")),
            new McpExtensionOperation("start_wave", "正常开战，招募弹窗关闭后开战；暂存未处理会拒绝。双方以0法力开始，小波按表中时间入场。全军原生NavMeshAgent导航、攻击落点预占与阻挡等待，规则状态机驱动交锋", false, Schema()),
            new McpExtensionOperation("next_wave", "正常流程胜利展示后自动进入下一波；兼容请求仅计时结束可用，不能提前跳过展示：不回血、阵亡英雄离队不复活；清临时状态/增益/护盾、重置普攻和技能冷却、法力归零、准备本波独立英雄卡，不能跳过奖励或战斗", false, Schema()),
            new McpExtensionOperation("choose_reward", "第4/8波后选择尚未持有的局内强化；援军令不可叠加", false, Schema("'reward':{'type':'string','enum':['Reinforcements','WideStorm','LongFreeze']}", "'reward'")),
            new McpExtensionOperation("pause", "编辑器验收诊断：暂停/恢复实际战斗便于采帧；已移除玩家战斗底板。不是跳波或改伤害", false, Schema("'paused':{'type':'boolean'}", "'paused'")),
            new McpExtensionOperation("set_speed", "验收诊断：实际战斗1/2倍推进；已移除玩家倍速按钮，不跳步或直接结算", false, Schema("'speed':{'type':'integer','enum':[1,2]}", "'speed'")),
            new McpExtensionOperation("pointer", "共用触屏/鼠标入口：begin/move/end/cancel；点击羁绊显示统一浮动tips，点击其他位置收起；用于验证tap即选中、点布阵框外空地取消选中、滑空地不改变机位、拖拽吸附最近点A、拖回候补召回、双击候补上场与取消；坐标左下0到1", false, Schema("'phase':{'type':'string','enum':['begin','move','end','cancel']},'x':{'type':'number','minimum':0,'maximum':1},'y':{'type':'number','minimum':0,'maximum':1}", "'phase','x','y'")),
            new McpExtensionOperation("capture_view", "保存实际GameView尺寸的场景和HUD合成渲染，默认540x960；编辑器截图不是手机截图", true, Schema()),
            new McpExtensionOperation("profile_capture", "编辑器诊断：start 解除限帧和垂直同步并记录逐帧 CPU/GC，stop 保存并恢复，status 只读状态；不修改战斗规则", false, Schema("'action':{'type':'string','enum':['start','stop','status']}", "'action'")),
            new McpExtensionOperation("performance", "最近240帧的帧间隔、尺寸和平台；编辑器数据不得作为手机帧率", true, Schema())
        };
        public McpHostResult Execute(string operation, JObject args)
        {
            var boot = ClientBootstrap.Current; var session = boot.App.Session;
            switch (operation)
            {
                case "profile_capture":
                    return McpHostResult.Success((string)args["action"] == "start" ? CombatPerformanceCapture.Start() : (string)args["action"] == "stop" ? CombatPerformanceCapture.Stop() : CombatPerformanceCapture.Status());
                case "overlay_probe":
                    if (args["gamma"] != null) UnityEngine.Rendering.Universal.LittleGameOverlayOutput.Enabled = (bool)args["gamma"];
                    if (args["scale"] != null) CombatOverlayProbe.SetScale((float)args["scale"]);
                    if (args["swatches"] != null) CombatOverlayProbe.SetSwatches(boot.View.Camera, (bool)args["swatches"]);
                    return McpHostResult.Success(boot.Hud.Snapshot());
                case "set_hud_preview":
                    string size = (string)args["size"];
                    if (size != "Portrait" && size != "HighResolution" && size != "Tall") return McpHostResult.Fail("不支持的布局验收尺寸");
                    CombatSceneInstaller.SetPreviewSize(size == "HighResolution" ? 1080 : 540, size == "HighResolution" ? 1920 : size == "Tall" ? 1200 : 960);
                    return McpHostResult.Success(new { requested = size, note = "下一编辑器帧后读取get_view确认实际尺寸；非手机截图" });
                case "set_hud_artwork": boot.Hud.SetHudArtwork((string)args["mode"]); return McpHostResult.Success(boot.Hud.Snapshot());
                case "set_recruitment_open": boot.Hud.SetRecruitmentOpen((bool)args["open"]); return McpHostResult.Success(boot.Hud.Snapshot());
                case "get_state": return McpHostResult.Success(session.Snapshot());
                case "get_view": return McpHostResult.Success(boot.Hud.Snapshot());
                case "get_events": var events = session.EventsAfter(0).ToArray(); return McpHostResult.Success(new { oldestSequence = events.FirstOrDefault()?.Sequence ?? 0, lastSequence = session.LastSequence, events = session.EventsAfter((long?)args["after"] ?? 0) });
                case "get_navigation":
                {
                    int filterId = (int?)args["unitId"] ?? 0;
                    return McpHostResult.Success(new
                    {
                        algorithm = boot.App.Navigation?.Backend ?? "unbound",
                        rvoActive = boot.App.Navigation != null,
                        fixedStep = BattleDefinitions.Step,
                        cpuTotalMs = session.NavigationCpuTicks * 1000.0 / System.Diagnostics.Stopwatch.Frequency,
                        units = session.Troops.Where(t => t.Deployed && (filterId == 0 || t.Id == filterId)).Select(t => new
                            { id = t.Id, aiState = t.AiState.ToString(), targetId = t.TargetId, x = t.X, z = t.Z, vx = t.Vx, vz = t.Vz, navigation = t.Navigation.Snapshot() }),
                        enemies = session.Enemies.Where(e => filterId == 0 || e.Id == filterId).Select(e => new
                            { id = e.Id, aiState = e.AiState.ToString(), targetId = e.TargetId, x = e.X, z = e.Z, vx = e.Vx, vz = e.Vz, navigation = e.Navigation.Snapshot() }),
                        native = boot.App.Navigation?.Snapshot()
                    });
                }
                case "get_definitions":
                    return McpHostResult.Success(new
                    {
                        rulesVersion = "current-20261130-independent-recruitment",
                        recruitment = new { values = BattleTables.Current.Economy.Values, heroes = BattleTables.Current.Economy.Heroes.Values, population = BattleTables.Current.Economy.Population.Values },
                        skillTiming = "弹道按实际角色及外观高度归一化后的源/目标挂点估算到达时刻；实战表现按规则排程到达，get_state.skills 返回 timingMode/projectileSpeed/impactAt，get_view.presentation.skillTimeline.active 返回 visualImpactAt 与 projectiles（出手点、世界倍率、投影包围盒）。预览仍不结算伤害。",
                        sameRuleEntry = "BattleApplication.Submit -> BattleSession.Execute",
                        deployBox = new { minX = BattleDefinitions.DeployMinX, maxX = BattleDefinitions.DeployMaxX, minZ = BattleDefinitions.DeployMinZ, maxZ = BattleDefinitions.DeployMaxZ },
                        professions = Enum.GetValues(typeof(UnitJob)).Cast<UnitJob>().Select(job => new
                        {
                            kind = job.ToString(), name = BattleDefinitions.Name((TroopKind)job), recruits = BattleTables.Current.RecruitPool(job)
                        }),
                        units = BattleTables.Current.Units.Select(u => new
                        {
                            id = u.Id, name = u.Name, job = u.Job.ToString(), race = u.Race.ToString(), grade = u.Grade.ToString(), role = u.Role,
                            health = u.Hp, attack = u.Attack, armor = u.Armor, magicResist = u.Resist, attackSpeed = u.AttacksPerSecond, moveSpeed = u.Move, range = u.Range,
                            skills = u.Skills.Select(s => s == null ? null : new { id = s.Id, name = s.Name, passive = s.Passive, cooldown = s.Cooldown })
                        }),
                        stage = Enumerable.Range(1, BattleDefinitions.TotalWaves).Select(w => new
                        {
                            wave = w, boss = BattleTables.Current.IsBoss(w), maxDeployedOverride = BattleTables.Current.DeployCap(w),
                            reward = BattleTables.Current.HasReward(w), enemySynergy = BattleTables.Current.HasEnemySynergy(w),
                            forecast = BattleTables.Current.Schedule(w, session.Seed).Select(e =>
                                new { kind = e.MonsterId, e.Batch, e.Star, e.Lane, e.At })
                        }),
                        synergies = BattleTables.Current.Synergies.Select(s => new
                        {
                            race = s.Race?.ToString(), job = s.Job?.ToString(), s.Count, stat = s.Stat.ToString(), s.Amount, s.Duration
                        }),
                        rules = new
                        {
                            layout = "horizontal_free_white_box_infinite_scroll",
                            avoidance = "unity_navmesh_agent_attack_slots",
                            navigation = "unity_navmesh_agent_attack_slots",
                            rvoActive = true,
                            blockedWait = true,
                            actualDisplacementVelocity = true,
                            autoMerge = true,
                            autoMergeScope = "three_alive_deployed_same_hero_and_star",
                            reserveUpgradeHint = "owned_alive_same_hero_and_star_count_at_least_three",
                            postWaveHeal = false,
                            reviveFallen = false,
                            enemyHitAnimation = false,
                            manaMax = BattleCombatant.MaxMana,
                            castPriority = new[] { 3, 2, 1 },
                            mergeIdentity = "heroId_and_star",
                            clampOutOfBoxDeploy = true,
                            doubleTapReserveDeploy = true,
                            dragToReserveRecall = true,
                            tapImmediateSelect = true,
                            selectionActionPanel = false,
                            noGateHp = true,
                            noFences = true,
                            postWaveRegroupRun = true,
                            failureCondition = "all_deployed_troops_dead",
                            waveTimeoutEnrage = BattleDefinitions.WaveTimeout,
                            turnSpeedGatedAttack = BattleDefinitions.AttackAngleTolerance,
                            recruitment = "independent_hero_cards",
                            startup = "fresh_run_empty_field_and_reserve_auto_open_recruitment",
                            initialGold = BattleTables.Current.Economy["InitialGold"],
                            popStart = BattleTables.Current.Economy["InitialPopulation"],
                            popMax = BattleTables.Current.Economy["PopulationLimit"],
                            popExpPerWave = 2,
                            mergeCount = 3,
                            reserveCapacity = 6,
                            waves = BattleDefinitions.TotalWaves,
                            firstRecruit = "empty_field_and_reserve_auto_deploy"
                        }
                    });
                case "capture_view": return McpHostResult.Success(CombatCapture.Capture(boot));
                case "performance": return McpHostResult.Success(boot.GetComponent<CombatDiagnostics>().Snapshot());
                case "pointer":
                    float x = (float)args["x"], y = (float)args["y"];
                    if (float.IsNaN(x) || float.IsInfinity(x) || float.IsNaN(y) || float.IsInfinity(y) || x < 0 || x > 1 || y < 0 || y > 1) return McpHostResult.Fail("坐标必须为0到1的有限数");
                    boot.Input.Pointer((string)args["phase"], new Vector2(x * Screen.width, y * Screen.height));
                    return McpHostResult.Success(new { inputDispatched = true, state = session.Snapshot() });
            }
            var c = new BattleCommand { UnitId = (int?)args["unitId"] ?? 0, OtherId = (int?)args["otherId"] ?? 0, ThirdId = (int?)args["thirdId"] ?? 0, Lane = (int?)args["lane"] ?? 0, Row = (int?)args["row"] ?? 0, Slot = (int?)args["slot"] ?? -1 };
            if (args["x"] != null && args["z"] != null) { c.UseWorldPos = true; c.TargetX = (float)args["x"]; c.TargetZ = (float)args["z"]; }
            switch (operation)
            {
                case "restart": c.Kind = CommandKind.NewRun; c.Seed = (int?)args["seed"] ?? 173; boot.Hud.ClearSelection(); break;
                case "refresh_recruitment": c.Kind = CommandKind.RefreshRecruitment; break;
                case "buy_recruit": c.Kind = CommandKind.BuyRecruit; break;
                case "buy_population_experience": c.Kind = CommandKind.BuyPopulationExperience; break;
                case "deploy": c.Kind = CommandKind.Deploy; break;
                case "recall": c.Kind = CommandKind.Recall; break;
                case "recycle": c.Kind = CommandKind.Recycle; break;
                case "merge": c.Kind = CommandKind.Merge; break;
                case "start_wave": c.Kind = CommandKind.StartWave; break;
                case "next_wave": c.Kind = CommandKind.NextWave; break;
                case "choose_reward": c.Kind = CommandKind.ChooseReward; c.Reward = (RewardKind)Enum.Parse(typeof(RewardKind), (string)args["reward"]); break;
                case "pause": c.Kind = CommandKind.Pause; c.Flag = (bool)args["paused"]; break;
                case "set_speed": c.Kind = CommandKind.SetSpeed; c.Speed = (int)args["speed"]; break;
                default: return McpHostResult.Fail("未知战斗操作");
            }
            boot.Hud.Submit(c); var result = boot.App.LastResult;
            return McpHostResult.Success(new { accepted = result.Accepted, reason = result.Reason, state = boot.App.Session.Snapshot() });
        }
    }
    internal static class CombatCapture
    {
        public static object Capture(ClientBootstrap boot)
        {
            var path = Path.GetFullPath("Library/KabuUnityMcp/Captures/combat-" + Guid.NewGuid().ToString("N") + ".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)); ScreenCapture.CaptureScreenshot(path);
            return new { path, width = Screen.width, height = Screen.height, pending = true, note = "实际GameView帧，下一帧写入；调用方等待文件存在后读取。非真机截图" };
        }
    }
}
