using LittleGame.Combat;
using System.Reflection;

static class WaveRecoveryTests
{
    static void Check(bool ok, string label) { if (!ok) throw new Exception(label); Console.WriteLine("PASS " + label); }
    public static void Run()
    {
        var s = NavigationTests.AttachStub(new BattleSession(173));
        for (int i = 0; i < 3; i++) s.Execute(new BattleCommand { Kind = CommandKind.Spin });
        var a = s.Troops[0]; var b = s.Troops[1];
        s.Execute(new BattleCommand { Kind = CommandKind.Deploy, UnitId = a.Id, Lane = 1, Row = 0 });
        s.Execute(new BattleCommand { Kind = CommandKind.Deploy, UnitId = b.Id, Lane = 0, Row = 0 });
        a.Hp = 37; b.Hp = 0;
        a.Mana = 99; a.Cooldown = 8; a.SkillReadyAt[0] = 90;
        a.Status.Apply(UnitStatus.Frozen, 1, 99);
        a.Status.Apply(UnitStatus.Silenced, 1, 99);
        a.Buffs.Apply(UnitModifier.Shield, "test", 500, 99);
        // 隔离结算边界；实际战斗另用Unity正常工具验收。
        typeof(BattleSession).GetMethod("FinishWave", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(s, null);
        Check(a.Hp == 37 && s.Troops.All(t => t.Id != b.Id), "过波不回血、阵亡离队不复活");
        Check(a.Mana == 0 && a.Cooldown == 0 && a.SkillReadyAt.All(c => c == 0) && a.Shield == 0 && !a.Status.Has(UnitStatus.Frozen, 0) && !a.Status.Has(UnitStatus.Silenced, 0), "过波清状态护盾法力和所有冷却");
        s.Execute(new BattleCommand { Kind = CommandKind.NextWave });
        Check(a.Hp == 37, "推进下一波不回血");
        s.Execute(new BattleCommand { Kind = CommandKind.Deploy, UnitId = a.Id, Lane = 2, Row = 1 });
        s.Execute(new BattleCommand { Kind = CommandKind.Spin });
        Check(a.Hp == 37, "移动和招募不治疗旧英雄");
        var save = s.Save();
        var restored = NavigationTests.AttachStub(BattleSession.Restore(save));
        Check(save.Version == 6 && restored.Troops.First(t => t.Id == a.Id).Hp == 37, "存档恢复保留剩余生命");
        Check(restored.Execute(new BattleCommand { Kind = CommandKind.StartWave }).Accepted && restored.Troops.First(t => t.Id == a.Id).Hp == 37, "开战不回血");
        save.Version = 5;
        Check(BattleSession.Restore(save).Troops.All(t => t.Hp > 0), "旧存档兼容（旧格式没有生命字段）");
        save.Version = 6; save.Troops[0].Hp = float.NaN;
        bool rejected = false;
        try { BattleSession.Restore(save); } catch (ArgumentException) { rejected = true; }
        Check(rejected, "拒绝无效生命存档");
    }
}
