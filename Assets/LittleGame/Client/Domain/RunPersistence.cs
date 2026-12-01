using System;
using System.Linq;

namespace LittleGame.Combat
{
    public sealed partial class BattleSession
    {
        public RunSave Save()
        {
            if (Phase == RunPhase.Fighting) throw new InvalidOperationException("战中使用开战前检查点恢复，不保存半帧状态");
            return new RunSave
            {
                Version = 7,
                FreeRecruitRefreshes = FreeRecruitRefreshes, Gold = Gold, ShopRevision = ShopRevision, RecruitOffers = (string[])recruitOffers.Clone(), RecruitRevealRemaining = RecruitRevealRemaining,
                DamageStatistics = damageStatistics.Select(r => new HeroDamageRecord { HeroId = r.HeroId, Star = r.Star, WaveDamage = r.WaveDamage, TotalDamage = r.TotalDamage }).ToList(),
                Seed = Seed,
                Wave = Wave,
                MarchDistance = MarchDistance,
                Spins = Spins,
                Misses = misses,
                SpinCount = spinCount,
                MaxDeployed = maxDeployed,
                PopExp = popExp,
                NextId = nextId,
                RandomState = random.State,
                Phase = Phase,
                Speed = Speed,
                Reels = (TroopKind[])Reels.Clone(),
                Troops = troops.Select(t => new SaveTroop
                {
                    Id = t.Id,
                    Kind = t.Kind,
                    Star = t.Star,
                    HeroId = t.Identity,
                    Lane = t.Lane,
                    Row = t.Row,
                    HomeX = t.HomeX,
                    HomeZ = t.HomeZ,
                    Hp = t.Hp,
                    HasHomePos = t.Deployed
                }).ToList(),
                Rewards = rewards.ToList(),
                PendingHeroes = pending.ToList()
            };
        }

        private static string LegacyHero(TroopKind kind) => kind == TroopKind.Frost ? "Skeleton_Mage" : BattleTables.Current.LegacyHero(kind);

        public static BattleSession Restore(RunSave save)
        {
            if (save == null || save.Version < 1 || save.Version > 7 || save.Wave < 1 || save.Wave > (save.Version < 5 ? 12 : BattleDefinitions.TotalWaves) || save.RandomState == 0 || save.Spins < 0 || save.Spins > 4 || save.Misses < 0 || save.Misses > 2 || save.Phase == RunPhase.Fighting || !Enum.IsDefined(typeof(RunPhase), save.Phase))
                throw new ArgumentException("不支持或损坏的远征存档");
            if (save.Troops == null || save.Troops.Count > 15 || save.Troops.Select(t => t.Id).Distinct().Count() != save.Troops.Count || save.Troops.Any(t => t.Id < 1 || t.Id >= save.NextId || t.Star < 1 || t.Star > 3 || !Enum.IsDefined(typeof(TroopKind), t.Kind) || (save.Version >= 5 && !string.IsNullOrEmpty(t.HeroId) && !BattleTables.Current.HasHero(t.HeroId)) || t.Lane < -1 || t.Lane > 2 || t.Row < -1 || t.Row > 2 || ((t.Lane == -1) != (t.Row == -1))))
                throw new ArgumentException("存档军团无效");
            if (save.Version >= 6 && save.Troops.Any(t => float.IsNaN(t.Hp) || float.IsInfinity(t.Hp) || t.Hp < 0f))
                throw new ArgumentException("存档生命无效");
            if (save.Troops.Count(t => t.Lane == -1) > 6 || (save.Phase != RunPhase.Preparation && !save.Troops.Any(t => t.Lane >= 0)))
                throw new ArgumentException("存档阵位冲突");
            if (save.Rewards == null || save.Rewards.Distinct().Count() != save.Rewards.Count || save.Rewards.Any(r => !Enum.IsDefined(typeof(RewardKind), r)) || save.Pending == null || save.Pending.Count > 3 || save.Pending.Any(k => !Enum.IsDefined(typeof(TroopKind), k)) || (save.Version >= 5 && (save.PendingHeroes == null || save.PendingHeroes.Count > 3 || save.PendingHeroes.Any(id => !BattleTables.Current.HasHero(id)))) || save.Reels == null || save.Reels.Length != 9 || save.Reels.Any(k => !Enum.IsDefined(typeof(TroopKind), k)) || (save.Speed != 1 && save.Speed != 2))
                throw new ArgumentException("存档奖励或转盘无效");

            if (save.Version >= 7 && (save.Gold < 0 || save.FreeRecruitRefreshes < 0 || save.FreeRecruitRefreshes > 1 || save.ShopRevision < 1 || save.RecruitOffers == null || save.RecruitOffers.Length != 3 || save.RecruitOffers.Any(h => h != null && !BattleTables.Current.Economy.Heroes.ContainsKey(h)) || float.IsNaN(save.RecruitRevealRemaining) || float.IsInfinity(save.RecruitRevealRemaining) || save.RecruitRevealRemaining < 0f || save.RecruitRevealRemaining > 2f)) throw new ArgumentException("招募经济存档无效");
            var session = new BattleSession(save.Seed);
            session.troops.Clear(); session.enemies.Clear(); session.events.Clear(); session.eventSequence = 0;
            session.Wave = Math.Min(save.Wave, BattleDefinitions.TotalWaves);
            session.spawns = null;
            session.MarchDistance = save.Version >= 3 && save.MarchDistance >= 0f ? save.MarchDistance : (save.Wave - 1) * 25f;
            session.Spins = save.Spins; session.misses = save.Misses; session.spinCount = save.SpinCount;
            int deployedCount = save.Troops.Count(t => t.Lane >= 0);
            int restoredCap = save.Version >= 2 && save.MaxDeployed >= 6 && save.MaxDeployed <= 9 ? save.MaxDeployed : Math.Max(6, Math.Min(9, deployedCount));
            session.maxDeployed = save.Version >= 7 ? Math.Max(session.Economy["InitialPopulation"], Math.Min(session.PopulationLimit, save.MaxDeployed)) : Math.Max(restoredCap, Math.Min(9, deployedCount));
            if (save.Version < 7) session.maxDeployed = Math.Max(deployedCount, Math.Min(session.maxDeployed, session.PopulationLimit));
            session.popExp = save.Version >= 2 && save.PopExp >= 0 ? save.PopExp : 0;
            session.nextId = save.NextId; session.random.State = save.RandomState; session.Phase = save.Wave > BattleDefinitions.TotalWaves && save.Phase != RunPhase.Lost ? RunPhase.Won : save.Phase;
            if (session.Wave == BattleDefinitions.TotalWaves && (session.Phase == RunPhase.WaveResult || session.Phase == RunPhase.Reward))
                session.Phase = RunPhase.Won;
            session.WaveVictoryDelayRemaining = 0f; session.VictoryActionsPending = false;
            session.WaveVictoryRemaining = session.Phase == RunPhase.WaveResult ? session.WaveVictoryDuration : 0f;
            session.Speed = save.Speed;
            session.Reels = (TroopKind[])save.Reels.Clone();
            session.rewards.AddRange(save.Rewards);
            session.pending.AddRange(save.Version >= 5 ? save.PendingHeroes : save.Pending.Select(LegacyHero));
            foreach (var t in save.Troops)
            {
                string heroId = !string.IsNullOrEmpty(t.HeroId) ? t.HeroId : LegacyHero(t.Kind);
                var troop = new Troop
                {
                    Id = t.Id,
                    Kind = (TroopKind)BattleTables.Current.Unit(heroId).Job,
                    Star = t.Star,
                    HeroId = heroId,
                    Lane = t.Lane,
                    Row = t.Row,
                    HomeX = t.HasHomePos && BattleDefinitions.IsInsideDeployBox(t.HomeX, t.HomeZ) ? t.HomeX : BattleDefinitions.CellX(t.Row),
                    HomeZ = t.HasHomePos && BattleDefinitions.IsInsideDeployBox(t.HomeX, t.HomeZ) ? t.HomeZ : BattleDefinitions.CellZ(t.Lane)
                };
                session.ResetTroop(troop, snapToHome: true, restoreHealth: true);
                if (save.Version >= 6) troop.Hp = t.Hp;
                session.troops.Add(troop);
            }
            if (save.DamageStatistics != null)
                foreach (var record in save.DamageStatistics)
                    if (record != null && !string.IsNullOrEmpty(record.HeroId) && BattleTables.Current.HasHero(record.HeroId) && record.WaveDamage >= 0f && !float.IsNaN(record.WaveDamage) && !float.IsInfinity(record.WaveDamage) && record.TotalDamage >= 0f && !float.IsNaN(record.TotalDamage) && !float.IsInfinity(record.TotalDamage))
                        session.damageStatistics.Add(new HeroDamageRecord { HeroId = record.HeroId, Star = Math.Max(1, Math.Min(3, record.Star)), WaveDamage = Math.Max(0, Math.Min(record.WaveDamage, record.TotalDamage)), TotalDamage = record.TotalDamage });
            session.RefreshTroopProperties();
            foreach (var unit in session.troops) unit.AiState = unit.Alive ? CombatAiState.Idle : CombatAiState.Dead;
            if (save.Version >= 7)
            {
                session.FreeRecruitRefreshes = save.FreeRecruitRefreshes; session.Gold = save.Gold; session.ShopRevision = save.ShopRevision;
                Array.Copy(save.RecruitOffers, session.recruitOffers, 3);
                session.RecruitRevealRemaining = save.RecruitRevealRemaining;
            }
            else { session.Gold = session.Economy["InitialGold"]; session.RefreshOffers(true); }
            session.Emit("run_restored", "已恢复最近准备或波后检查点；战中退出重打本波，随机结果不重抽");
            return session;
        }
    }
}
