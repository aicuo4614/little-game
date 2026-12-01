using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace LittleGame.Combat
{
    public sealed class RecruitDefinition { public string HeroId; public int Tier, Price; }
    public sealed class PopulationDefinition { public int Level, Experience; public int[] Odds; }
    public sealed class BattleEconomyRules
    {
        public readonly Dictionary<string, int> Values;
        public readonly Dictionary<string, RecruitDefinition> Heroes;
        public readonly Dictionary<int, PopulationDefinition> Population;
        public int this[string key] => Values[key];
        public BattleEconomyRules(Func<string, string> read, IEnumerable<UnitDefinition> units)
        {
            Values = Rows(read("economy"), 2).ToDictionary(r => r[0], r => Int(r[1]));
            Heroes = Rows(read("recruitment"), 3).ToDictionary(r => r[0], r => new RecruitDefinition { HeroId = r[0], Tier = Int(r[1]), Price = Int(r[2]) });
            Population = Rows(read("population"), 5).ToDictionary(r => Int(r[0]), r => new PopulationDefinition { Level = Int(r[0]), Experience = Int(r[1]), Odds = r.Skip(2).Select(Int).ToArray() });
            string[] keys = { "InitialGold", "WaveGold", "BossBonus", "RefreshCost", "ExperienceCost", "ExperienceAmount", "InitialPopulation", "PopulationLimit", "RevealMilliseconds", "WaveVictoryMilliseconds", "WaveVictoryDelayMilliseconds" };
            if (keys.Any(k => !Values.ContainsKey(k)) || this["RefreshCost"] < 1 || this["ExperienceCost"] < 1 || this["ExperienceAmount"] < 1 || this["WaveVictoryDelayMilliseconds"] > 30000 || this["WaveVictoryMilliseconds"] < 1 || this["WaveVictoryMilliseconds"] > 30000 || this["RevealMilliseconds"] < 1 || this["PopulationLimit"] > 10 || this["InitialPopulation"] < 1 || this["InitialPopulation"] > this["PopulationLimit"])
                throw new InvalidDataException("经济配置缺失或范围无效");
            if (!units.Where(u => u.Grade == UnitGrade.Hero).Select(u => u.Id).OrderBy(x => x).SequenceEqual(Heroes.Keys.OrderBy(x => x)) || Heroes.Values.Any(h => h.Price < 1 || h.Tier < 1 || h.Tier > 3)) throw new InvalidDataException("英雄费用/品质表无效");
            for (int level = 1; level <= 10; level++)
                if (!Population.TryGetValue(level, out var p) || p.Odds.Sum() != 100 || (level < this["PopulationLimit"] && p.Experience < 1) || p.Odds.Where((odds, i) => odds > 0 && !Heroes.Values.Any(h => h.Tier == i + 1)).Any()) throw new InvalidDataException("人口配置缺失或品质概率无效");
        }
        private static string[][] Rows(string text, int columns)
        {
            var rows = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(l => l.Split(',').Select(s => s.Trim()).ToArray()).ToArray();
            if (rows.Any(r => r.Length != columns)) throw new InvalidDataException("经济配表列数错误");
            return rows;
        }
        private static int Int(string s) => int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) && n >= 0 ? n : throw new InvalidDataException("经济配表数值无效：" + s);
    }

    public sealed partial class BattleSession
    {
        private readonly string[] recruitOffers = new string[3];
        public float WaveVictoryDuration => Economy["WaveVictoryMilliseconds"] / 1000f;
        public float WaveVictoryRemaining { get; private set; }
        public float WaveVictoryDelay => Economy["WaveVictoryDelayMilliseconds"] / 1000f;
        public float WaveVictoryDelayRemaining { get; private set; }
        public bool VictoryActionsPending { get; set; }
        public bool VictoryBuffering => Phase == RunPhase.WaveResult && (WaveVictoryDelayRemaining > 0f || VictoryActionsPending);
        public bool CanUseRecruitment => Phase != RunPhase.Won && Phase != RunPhase.Lost;
        public int Gold { get; private set; }
        public int ShopRevision { get; private set; }
        public int FreeRecruitRefreshes { get; private set; }
        public int RecruitRefreshCost => FreeRecruitRefreshes > 0 ? 0 : Economy["RefreshCost"];
        public float RecruitRevealRemaining { get; private set; }
        public bool RecruitBusy => RecruitRevealRemaining > 0f;
        public IReadOnlyList<string> RecruitOffers => recruitOffers;
        public BattleEconomyRules Economy => BattleTables.Current.Economy;
        public int PopulationLimit => BattleTables.Current.DeployCap(Wave) > 0 ? Math.Min(Economy["PopulationLimit"], BattleTables.Current.DeployCap(Wave)) : Economy["PopulationLimit"];
        public bool CanRecruitUpgrade(string hero) => !string.IsNullOrEmpty(hero) && troops.Count(t => t.Alive && t.Identity == hero && t.Star == 1) >= 2;

        private void RefreshOffers(bool initial, int paidCost = 0)
        {
            var probabilities = Economy.Population[MaxDeployed].Odds;
            for (int slot = 0; slot < recruitOffers.Length; slot++)
            {
                int choice = random.Next(100), tier = 1;
                while (tier < 3 && choice >= probabilities[tier - 1]) { choice -= probabilities[tier - 1]; tier++; }
                var pool = Economy.Heroes.Values.Where(h => h.Tier == tier).OrderBy(h => h.HeroId, StringComparer.Ordinal).ToArray();
                recruitOffers[slot] = pool[random.Next(pool.Length)].HeroId;
            }
            if (initial && Wave == 1) recruitOffers[0] = "Knight"; // 首局提供可靠前排选项，仍由玩家购买。
            ShopRevision++;
            RecruitRevealRemaining = Economy["RevealMilliseconds"] / 1000f;
            Emit("shop_refreshed", initial ? "本波招募英雄已准备" : "招募英雄已刷新", amount: paidCost);
        }

        public void AdvancePreparation(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0 || seconds > 60) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (RecruitBusy)
            {
                RecruitRevealRemaining = Math.Max(0f, RecruitRevealRemaining - seconds);
                if (!RecruitBusy) Emit("shop_revealed", "招募英雄揭晓完成");
            }
            if (Phase == RunPhase.WaveResult)
            {
                if (VictoryBuffering)
                {
                    WaveVictoryDelayRemaining = Math.Max(0f, WaveVictoryDelayRemaining - seconds);
                    return;
                }
                WaveVictoryRemaining = Math.Max(0f, WaveVictoryRemaining - seconds);
                if (WaveVictoryRemaining <= 0f)
                {
                    if (BattleTables.Current.HasReward(Wave)) { Phase = RunPhase.Reward; Emit("wave_reward_ready", "选择远征奖励"); }
                    else Execute(new BattleCommand { Kind = CommandKind.NextWave });
                }
                return;
            }

        }

        private CommandResult RefreshRecruitment()
        {
            int cost = RecruitRefreshCost;
            if (Gold < cost) return Reject("金币不足，无法刷新");
            Gold -= cost;
            if (FreeRecruitRefreshes > 0) FreeRecruitRefreshes--;
            RefreshOffers(false, cost);
            return new CommandResult(true, cost == 0 ? "援军令免费刷新" : "招募刷新，扣除" + cost + "金币");
        }

        private CommandResult BuyRecruit(int slot)
        {
            if (slot < 0 || slot >= recruitOffers.Length || string.IsNullOrEmpty(recruitOffers[slot])) return Reject("招募位置无效或已经购买");
            string hero = recruitOffers[slot];
            var offer = Economy.Heroes[hero];
            bool autoDeploy = troops.Count == 0;
            bool upgrading = CanRecruitUpgrade(hero);
            if (!autoDeploy && !upgrading && troops.Count(t => !t.Deployed) >= BattleDefinitions.ReserveCapacity) return Reject("候补军团已满，请先部署或遣散");
            if (Gold < offer.Price) return Reject("金币不足，无法招募");
            Gold -= offer.Price;
            recruitOffers[slot] = null;
            AddTroop(hero, autoDeploy ? 1 : -1, autoDeploy ? 0 : -1);
            var recruited = troops.Last();
            Emit("hero_recruited", BattleTables.Current.Unit(hero).Name + (autoDeploy ? "自动上场" : "进入候补"), recruited.Id, amount: offer.Price);
            DrainPendingAndAutoMerge();
            return new CommandResult(true, upgrading ? "英雄已自动合成升星" : autoDeploy ? "首名英雄已自动上场" : "英雄已进入候补军团");
        }

        private CommandResult BuyPopulationExperience()
        {
            if (MaxDeployed >= PopulationLimit) return Reject("本关军团人口已满");
            if (Gold < Economy["ExperienceCost"]) return Reject("金币不足，无法提升人口");
            Gold -= Economy["ExperienceCost"];
            GrantWavePopExp(Economy["ExperienceAmount"]);
            Emit("population_experience_bought", "获得" + Economy["ExperienceAmount"] + "点人口经验", amount: Economy["ExperienceCost"]);
            return new CommandResult(true, "获得" + Economy["ExperienceAmount"] + "点人口经验");
        }

        private object EconomySnapshot() => new
        {
            gold = Gold, shopRevision = ShopRevision, revealing = RecruitBusy, revealRemaining = RecruitRevealRemaining,
            refreshCost = RecruitRefreshCost, freeRefreshes = FreeRecruitRefreshes, experienceCost = Economy["ExperienceCost"], experienceAmount = Economy["ExperienceAmount"],
            population = MaxDeployed, populationLimit = PopulationLimit, populationExperience = PopExp, populationExperienceNeeded = PopExpNeeded,
            tierOdds = Economy.Population[MaxDeployed].Odds,
            offers = recruitOffers.Select((hero, slot) => new { slot, heroId = hero, sold = hero == null,
                price = hero == null ? 0 : Economy.Heroes[hero].Price, tier = hero == null ? 0 : Economy.Heroes[hero].Tier,
                canUpgrade = CanRecruitUpgrade(hero) })
        };
    }
}
