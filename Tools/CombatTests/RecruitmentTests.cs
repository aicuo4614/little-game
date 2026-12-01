using LittleGame.Combat;
using System.Reflection;
using System.Text.Json;

static class RecruitmentTests
{
    static readonly List<string> checks = new();
    static void Check(bool value, string name) { if (!value) throw new Exception(name); checks.Add(name); }
    static CommandResult Do(BattleSession s, CommandKind kind, int slot = 0) => s.Execute(new BattleCommand { Kind = kind, Slot = slot });
    static BattleSession Fresh(int seed = 173) { var s = NavigationTests.AttachStub(new BattleSession(seed)); s.AdvancePreparation(1); return s; }
    static BattleSession Restore(RunSave save) { var s = NavigationTests.AttachStub(BattleSession.Restore(save)); s.AdvancePreparation(1); return s; }
    public static void Run()
    {
        var s = NavigationTests.AttachStub(new BattleSession(173));
        Check(s.Troops.Count == 0 && s.Gold == 1 && s.MaxDeployed == 3 && s.PopulationLimit == 7 && s.RecruitOffers.Count == 3 && s.Economy.Heroes[s.RecruitOffers[0]].Price == 1, "空场空候补1金币开局，首组有可负担英雄");
        Check(!Do(s, CommandKind.BuyRecruit).Accepted && !Do(s, CommandKind.RefreshRecruitment).Accepted && !Do(s, CommandKind.BuyPopulationExperience).Accepted && s.Gold == 1, "揭晓期间拒绝连点购买刷新和买经验且不扣款");
        s.AdvancePreparation(1);
        Check(!Do(s, CommandKind.StartWave).Accepted, "空场禁止开战");
        Check(Do(s, CommandKind.BuyRecruit).Accepted && s.Gold == 0 && s.Troops.Count == 1 && s.Troops[0].Deployed && s.RecruitOffers[0] == null, "首名购买自动上场、扣款、标记售出");
        Check(!Do(s, CommandKind.BuyRecruit).Accepted && s.Gold == 0, "同一槽不可重复购买");
        Check(!Do(s, CommandKind.BuyRecruit, 1).Accepted && !Do(s, CommandKind.RefreshRecruitment).Accepted && !Do(s, CommandKind.BuyPopulationExperience).Accepted && s.Gold == 0, "开局买入首名后余额为零，不能透支");
        // 后续人口与多次购买边界使用独立预算夹具，不给正式开局额外金币。
        var budget = s.Save(); budget.Gold = 9; s = Restore(budget);
        Check(Do(s, CommandKind.BuyPopulationExperience).Accepted && s.MaxDeployed == 4 && s.PopExp == 0 && s.Gold == 5, "买人口经验跨级与金币正确");
        int price = s.Economy.Heroes[s.RecruitOffers[1]].Price;
        Check(Do(s, CommandKind.BuyRecruit, 1).Accepted && s.Troops.Count == 2 && !s.Troops[1].Deployed && s.Gold == 5 - price, "后续英雄进入候补");
        s.Troops[0].Hp = 37;
        var save = s.Save(); var restored = Restore(save);
        Check(save.Version == 7 && restored.Gold == s.Gold && restored.RecruitOffers.SequenceEqual(s.RecruitOffers) && restored.ShopRevision == s.ShopRevision && restored.Troops[0].Hp == 37, "保存恢复金币售出状态人口和生命，不重抽");
        save.Gold = 0; var poor = Restore(save); int revision = poor.ShopRevision;
        Check(!Do(poor, CommandKind.RefreshRecruitment).Accepted && !Do(poor, CommandKind.BuyPopulationExperience).Accepted && poor.Gold == 0 && poor.ShopRevision == revision, "金币不足不扣款不刷新");
        save.Gold = 100; save.MaxDeployed = 7; var full = Restore(save);
        Check(!Do(full, CommandKind.BuyPopulationExperience).Accepted && full.Gold == 100, "人口封顶禁止继续购买");
        // 构造隔离数据验证同名收集与满候补；真实招募流程另由Unity正常玩法验收。
        save = Fresh().Save(); save.Gold = 100; save.RecruitOffers = new[] { "Knight", "Knight", "Knight" };
        var merge = Restore(save);
        Do(merge, CommandKind.BuyRecruit, 0); Do(merge, CommandKind.BuyRecruit, 1);
        Check(merge.CanRecruitUpgrade("Knight") && merge.Troops.All(t => t.Star == 1), "招募第三名时提示可升星，前两名不自动合成");
        merge.Troops[0].Hp = 37;
        int hostId = merge.Troops[0].Id; float hx = merge.Troops[0].HomeX;
        Do(merge, CommandKind.BuyRecruit, 2);
        Check(merge.Troops.Count == 1 && merge.Troops[0].Id == hostId && merge.Troops[0].Deployed && merge.Troops[0].HomeX == hx && merge.Troops[0].Star == 2 && merge.Troops[0].Hp == 37, "招募跨场上候补三合一、宿主站位生命保留");
        var u = merge.Troops[0];u.Mana = 95;u.Cooldown = 5;u.SkillReadyAt[0] = 90;u.Status.Apply(UnitStatus.Frozen, 1, 99);u.Buffs.Apply(UnitModifier.Shield, "test", 400, 99);
        int goldBefore = merge.Gold;
        typeof(BattleSession).GetMethod("FinishWave", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(merge, null);
        Check(u.Hp == 37 && u.Mana == 0 && u.Cooldown == 0 && u.SkillReadyAt.All(t => t == 0) && u.Shield == 0 && !u.Status.Has(UnitStatus.Frozen, 0) && merge.Gold == goldBefore + 6, "波后残血、状态护盾冷却法力重置和补给金币");
        Check(!Do(merge, CommandKind.NextWave).Accepted, "胜利倒计时不能手动跳过");
        float frozenX = u.X, frozenZ = u.Z;
        merge.VictoryActionsPending = true;
        merge.StepRegroup(.1f); merge.AdvancePreparation(.8f);
        Check(u.X == frozenX && u.Z == frozenZ && merge.VictoryBuffering && merge.WaveVictoryRemaining == merge.WaveVictoryDuration, "缓冲原地等待，演出未完成不显示小结");
        merge.AdvancePreparation(1);
        Check(merge.WaveVictoryRemaining == merge.WaveVictoryDuration, "攻击收招可超过最短配置延迟");
        merge.VictoryActionsPending = false;
        merge.AdvancePreparation(merge.WaveVictoryDuration * .5f);
        Check(merge.Phase == RunPhase.WaveResult, "胜利页保留配置时长");
        merge.AdvancePreparation(merge.WaveVictoryDuration);
        Check(merge.Phase == RunPhase.Preparation && merge.Wave == 2, "计时结束自动准备下一波");
        Check(u.Hp == 37 && merge.RecruitBusy && merge.RecruitOffers.All(h => h != null), "下一波新卡排、生命保留");
        merge.AdvancePreparation(1);Check(Do(merge, CommandKind.StartWave).Accepted && u.Hp == 37, "开战不回血");
        Check(Do(merge, CommandKind.RefreshRecruitment).Accepted, "战斗中允许付费刷新");
        merge.AdvancePreparation(1);
        Check(Do(merge, CommandKind.BuyRecruit).Accepted, "战斗中揭晓后允许购买");
        var richSave = Fresh().Save(); richSave.Gold=100;
        var battleShop = Restore(richSave); Do(battleShop, CommandKind.BuyRecruit); Do(battleShop, CommandKind.StartWave);
        Check(Do(battleShop, CommandKind.BuyPopulationExperience).Accepted, "战斗中允许购买人口经验");
        var capacitySave = Fresh().Save(); capacitySave.Gold = 100; capacitySave.NextId = 8;
        capacitySave.RecruitOffers = new[] { "Knight", "Knight", "Knight" };
        capacitySave.Troops = Enumerable.Range(1, 7).Select(id => new SaveTroop { Id = id, HeroId = "Knight", Kind = TroopKind.Shield, Star = 1, Hp = 360, Lane = id == 1 ? 1 : -1, Row = id == 1 ? 0 : -1 }).ToList();
        var capacity = Restore(capacitySave);
        Check(Do(capacity, CommandKind.BuyRecruit).Accepted && capacity.Gold == 99 && capacity.Troops.Count(t => !t.Deployed) < 6, "满候补先合成腾空间再判断容量");
        capacitySave.Troops = capacitySave.Troops.Skip(1).Take(1).ToList();
        var reserveOnly = Restore(capacitySave);
        Do(reserveOnly, CommandKind.BuyRecruit);
        Check(reserveOnly.DeployedCount == 0 && reserveOnly.Troops.Count == 2, "场上空但已有候补时不自动上场新英雄");
        // 满人口/满候补：仅招募本身凑齐第三张，不借助额外阵位。
        var edge = Fresh().Save(); edge.Gold = 100; edge.MaxDeployed = 3; edge.NextId = 20;
        edge.RecruitOffers = new[] { "Knight", "Knight", "Knight" };
        edge.Troops = new List<SaveTroop> {
            new SaveTroop { Id=1, HeroId="Knight", Star=1, Hp=37, Lane=1, Row=0 },
            new SaveTroop { Id=2, HeroId="Ranger", Star=1, Hp=50, Lane=0, Row=1 },
            new SaveTroop { Id=3, HeroId="Mage", Star=1, Hp=50, Lane=2, Row=1 },
            new SaveTroop { Id=4, HeroId="Knight", Star=1, Hp=50, Lane=-1, Row=-1 }
        };
        var popFull = Restore(edge);
        Check(popFull.DeployedCount == 3 && Do(popFull, CommandKind.BuyRecruit).Accepted && popFull.Troops.Single(t=>t.Id==1).Star==2 && popFull.DeployedCount==3, "满人口场上A+候补A+购买A直接场上升星");
        edge.Troops = new List<SaveTroop> {
            new SaveTroop { Id=1, HeroId="Ranger", Star=1, Hp=50, Lane=1, Row=0 },
            new SaveTroop { Id=2, HeroId="Mage", Star=1, Hp=50, Lane=0, Row=1 },
            new SaveTroop { Id=3, HeroId="Rogue", Star=1, Hp=50, Lane=2, Row=1 },
            new SaveTroop { Id=4, HeroId="Knight", Star=1, Hp=37, Lane=-1, Row=-1 },
            new SaveTroop { Id=5, HeroId="Knight", Star=1, Hp=50, Lane=-1, Row=-1 },
            new SaveTroop { Id=6, HeroId="Mage", Star=1, Hp=50, Lane=-1, Row=-1 },
            new SaveTroop { Id=7, HeroId="Ranger", Star=1, Hp=50, Lane=-1, Row=-1 },
            new SaveTroop { Id=8, HeroId="Rogue", Star=1, Hp=50, Lane=-1, Row=-1 },
            new SaveTroop { Id=9, HeroId="Mage", Star=2, Hp=50, Lane=-1, Row=-1 }
        };
        var benchFull = Restore(edge);
        Check(benchFull.DeployedCount==3 && benchFull.Troops.Count(t=>!t.Deployed)==6 && Do(benchFull,CommandKind.BuyRecruit).Accepted && benchFull.Troops.Single(t=>t.Id==4).Star==2 && !benchFull.Troops.Single(t=>t.Id==4).Deployed && benchFull.Troops.Single(t=>t.Id==4).Hp==37, "满人口且满候补，候补A+A+购买A原地升星且不回血");
        edge.RecruitOffers[0]="Rogue";
        edge.Troops.RemoveAll(t=>t.Id==8); edge.Troops.Add(new SaveTroop {Id=10,HeroId="Ranger",Star=2,Hp=50,Lane=-1,Row=-1});
        var noMerge = Restore(edge); int countBefore=noMerge.Troops.Count;
        Check(!Do(noMerge,CommandKind.BuyRecruit).Accepted && noMerge.Gold==100 && noMerge.Troops.Count==countBefore && noMerge.RecruitOffers[0]=="Rogue", "满候补且无法升星拒绝购买，金币与卡片不变");
        edge.RecruitOffers[0]="Knight";
        edge.Troops.RemoveAll(t=>t.Id==1 || t.Id==6 || t.Id==7); edge.Troops.Add(new SaveTroop {Id=11,HeroId="Knight",Star=2,Hp=30,Lane=1,Row=2}); edge.Troops.Add(new SaveTroop {Id=12,HeroId="Knight",Star=2,Hp=50,Lane=-1,Row=-1});
        var chain = Restore(edge); Check(Do(chain,CommandKind.BuyRecruit).Accepted && chain.Troops.Single(t=>t.Id==11).Star==3 && chain.Troops.Single(t=>t.Id==11).Hp==30, "招募连续一星到二星再到三星，优先场上宿主且保留生命");
        var liveSave = popFull.Save(); liveSave.Gold=100; liveSave.NextId=81; liveSave.RecruitOffers[0]="Knight";
        liveSave.Troops.Add(new SaveTroop {Id=80,HeroId="Knight",Star=1,Hp=80,Lane=-1,Row=-1});
        liveSave.Troops.First(t=>t.Id==1).Star=1;
        var liveMerge=Restore(liveSave); Do(liveMerge,CommandKind.StartWave);
        var liveHost=liveMerge.Troops.First(t=>t.Id==1); liveHost.X=3;liveHost.Z=2;liveHost.Mana=57;liveHost.Cooldown=.7f;
        Check(Do(liveMerge,CommandKind.BuyRecruit).Accepted && liveHost.Star==2 && liveHost.X==3 && liveHost.Z==2 && liveHost.Mana==57 && liveHost.Cooldown==.7f, "战斗中招募升星保留宿主位置法力与攻击冷却");
        var rewardSave = popFull.Save(); rewardSave.Wave=4; rewardSave.Phase=RunPhase.WaveResult;
        var rewardRun = Restore(rewardSave); rewardRun.AdvancePreparation(30);
        Check(rewardRun.Phase==RunPhase.Reward && rewardRun.Wave==4, "胜利展示后进入已有奖励选择，不跳奖励");
        Check(rewardRun.Execute(new BattleCommand {Kind=CommandKind.ChooseReward,Reward=RewardKind.Reinforcements}).Accepted && rewardRun.Phase==RunPhase.Preparation && rewardRun.Wave==5, "选奖励后直接进入下波招募，不需继续按钮");
        var bulk = Fresh().Save();bulk.Gold = 50000;bulk.MaxDeployed = 7;var sampler = Restore(bulk);var tiers = new int[3];
        for (int n = 0; n < 2000; n++) { Do(sampler, CommandKind.RefreshRecruitment);sampler.AdvancePreparation(1);foreach (var h in sampler.RecruitOffers) tiers[sampler.Economy.Heroes[h].Tier - 1]++; }
        Check(tiers.Select((count, i) => Math.Abs(count / 60.0 - sampler.Economy.Population[7].Odds[i]) < 3).All(x => x), "6000个招募位品质条件出率在设定值±3个百分点内");
        save = sampler.Save();save.RecruitOffers[0] = "invalid";bool rejected = false;try { BattleSession.Restore(save); } catch (ArgumentException) { rejected = true; }Check(rejected, "损坏英雄卡存档拒绝");
        var campaigns = new List<object>();
        foreach (int seed in new[] { 173, 7, 91 })
        {
            var run = Fresh(seed);int limit = 0;
            while (run.Phase != RunPhase.Won && run.Phase != RunPhase.Lost && limit++ < 30000)
            {
                if (run.Phase == RunPhase.Preparation)
                {
                    run.AdvancePreparation(1);
                    // 合理的正常策略：先购买可升星或缺失英雄，再部署，保留人口成长预算。
                    for (int i = 0; i < 3; i++) if (run.RecruitOffers[i] != null && run.Gold >= run.Economy.Heroes[run.RecruitOffers[i]].Price && (run.Troops.Count < run.MaxDeployed + 2 || run.CanRecruitUpgrade(run.RecruitOffers[i]))) Do(run, CommandKind.BuyRecruit, i);
                    foreach (var troop in run.Troops.Where(t => !t.Deployed).OrderByDescending(t => run.CanMerge(t)).ToArray())
                        if (run.DeployedCount < run.MaxDeployed && run.FindAutoDeployPosition(troop, out float x, out float z)) run.Execute(new BattleCommand { Kind = CommandKind.Deploy, UnitId = troop.Id, UseWorldPos = true, TargetX = x, TargetZ = z });
                    if (run.Gold >= 6 && run.MaxDeployed < run.PopulationLimit) Do(run, CommandKind.BuyPopulationExperience);
                    Do(run, CommandKind.StartWave);
                }
                else if (run.Phase == RunPhase.WaveResult) run.AdvancePreparation(2);
                else if (run.Phase == RunPhase.Reward) run.Execute(new BattleCommand { Kind = CommandKind.ChooseReward, Reward = !run.Rewards.Contains(RewardKind.Reinforcements) ? RewardKind.Reinforcements : RewardKind.WideStorm });
                else run.Advance(.05f);
            }
            Check(run.Phase == RunPhase.Won || run.Phase == RunPhase.Lost, "正常规则远征可结局 seed=" + seed);
            campaigns.Add(new { seed, phase = run.Phase.ToString(), run.Wave, run.Gold, population = run.MaxDeployed });
        }
        Directory.CreateDirectory("Reports/Combat/20261201-hud-interactions");
        var report = new { checks, tierSamples = tiers, campaigns, platform = "纯规则导航桩，非Unity/手机平衡结论" };
        File.WriteAllText("Reports/Combat/20261201-hud-interactions/domain-tests.json", JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine(JsonSerializer.Serialize(report));
    }
}
