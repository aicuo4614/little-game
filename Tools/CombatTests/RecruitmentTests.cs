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
        Do(merge, CommandKind.BuyRecruit, 2);
        Check(merge.Troops.Count == 3 && merge.Troops.Where(t => !t.Deployed).All(merge.CanMerge), "三名已收集，候补提示但不吞卡");
        var ids = merge.Troops.Select(t => t.Id).ToArray(); merge.Troops[0].Hp = 37;
        Check(!merge.Execute(new BattleCommand { Kind = CommandKind.Merge, UnitId = ids[0], OtherId = ids[1], ThirdId = ids[2] }).Accepted, "MCP合成不能绕过候补上阵");
        merge.Execute(new BattleCommand { Kind = CommandKind.Deploy, UnitId = ids[1], Lane = 0, Row = 0 });
        merge.Execute(new BattleCommand { Kind = CommandKind.Deploy, UnitId = ids[2], Lane = 2, Row = 0 });
        Check(merge.Troops.Count == 1 && merge.Troops[0].Star == 2 && merge.Troops[0].Hp == 37, "场上三合一、宿主不回血");
        var u = merge.Troops[0];u.Mana = 95;u.Cooldown = 5;u.SkillReadyAt[0] = 90;u.Status.Apply(UnitStatus.Frozen, 1, 99);u.Buffs.Apply(UnitModifier.Shield, "test", 400, 99);
        int goldBefore = merge.Gold;
        typeof(BattleSession).GetMethod("FinishWave", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(merge, null);
        Check(u.Hp == 37 && u.Mana == 0 && u.Cooldown == 0 && u.SkillReadyAt.All(t => t == 0) && u.Shield == 0 && !u.Status.Has(UnitStatus.Frozen, 0) && merge.Gold == goldBefore + 6, "波后残血、状态护盾冷却法力重置和补给金币");
        Do(merge, CommandKind.NextWave);Check(u.Hp == 37 && merge.RecruitBusy && merge.RecruitOffers.All(h => h != null), "下一波新卡排、生命保留");
        merge.AdvancePreparation(1);Check(Do(merge, CommandKind.StartWave).Accepted && u.Hp == 37, "开战不回血");
        Check(!Do(merge, CommandKind.BuyRecruit).Accepted && !Do(merge, CommandKind.RefreshRecruitment).Accepted && !Do(merge, CommandKind.BuyPopulationExperience).Accepted, "战斗禁止购买刷新买人口");
        var capacitySave = Fresh().Save(); capacitySave.Gold = 100; capacitySave.NextId = 8;
        capacitySave.RecruitOffers = new[] { "Knight", "Knight", "Knight" };
        capacitySave.Troops = Enumerable.Range(1, 7).Select(id => new SaveTroop { Id = id, HeroId = "Knight", Kind = TroopKind.Shield, Star = 1, Hp = 360, Lane = id == 1 ? 1 : -1, Row = id == 1 ? 0 : -1 }).ToList();
        var capacity = Restore(capacitySave);
        Check(!Do(capacity, CommandKind.BuyRecruit).Accepted && capacity.Gold == 100 && capacity.RecruitOffers[0] == "Knight", "满候补不扣钱、不吞招募卡、不直接合成腾空间");
        capacitySave.Troops = capacitySave.Troops.Skip(1).Take(1).ToList();
        var reserveOnly = Restore(capacitySave);
        Do(reserveOnly, CommandKind.BuyRecruit);
        Check(reserveOnly.DeployedCount == 0 && reserveOnly.Troops.Count == 2, "场上空但已有候补时不自动上场新英雄");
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
                else if (run.Phase == RunPhase.WaveResult) Do(run, CommandKind.NextWave);
                else if (run.Phase == RunPhase.Reward) run.Execute(new BattleCommand { Kind = CommandKind.ChooseReward, Reward = !run.Rewards.Contains(RewardKind.Reinforcements) ? RewardKind.Reinforcements : RewardKind.WideStorm });
                else run.Advance(.05f);
            }
            Check(run.Phase == RunPhase.Won || run.Phase == RunPhase.Lost, "正常规则远征可结局 seed=" + seed);
            campaigns.Add(new { seed, phase = run.Phase.ToString(), run.Wave, run.Gold, population = run.MaxDeployed });
        }
        Directory.CreateDirectory("Reports/Combat/20261130-recruitment");
        var report = new { checks, tierSamples = tiers, campaigns, platform = "纯规则导航桩，非Unity/手机平衡结论" };
        File.WriteAllText("Reports/Combat/20261130-recruitment/domain-tests.json", JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine(JsonSerializer.Serialize(report));
    }
}
