using LittleGame.Combat;

static class SkillPointTests
{
    public static void Run()
    {
        var skill = new BattleSkillDefinition { UnitKind = "Archer", Trigger = "BasicAttack",
            LaunchAt = .1f, ImpactAt = .4f, RecoveryEnd = .6f, ProjectileSpeed = 10f,
            ProjectileSourceX = 0, ProjectileSourceY = 0, ProjectileSourceZ = 0 };
        skill.ProjectileSourcePoints["Ranger"] = new[] { 0f, 0f, 1f };
        skill.ProjectileSourcePoints["Skeleton_Minion"] = new[] { 0f, 0f, 2f };
        skill.ProjectileTargetPoints["Grunt"] = new[] { 0f, 0f, 0f };
        void Equal(float actual, float expected)
        { if (Math.Abs(actual - expected) > .0001f) throw new Exception($"{actual} != {expected}"); }
        // 角色朝 +X，同一条时间轴的两个实际角色采用各自出手点。
        Equal(skill.ResolveImpact(5, 0, 90, 0, 1, 1, "Grunt", "Ranger"), .5f);
        Equal(skill.ResolveImpact(5, 0, 90, 0, 1, 1, "Grunt", "Skeleton_Minion"), .4f);
        // 升星体型改变出手位置，同时保留最短飞行段。
        Equal(skill.ResolveImpact(5, 0, 90, 0, 2, 1, "Grunt", "Skeleton_Minion"), .25f);
        Equal(skill.ResolveImpact(5, 0, 90, 0, 1, 1, "Grunt", "Unknown"), .6f);
        skill.Validate();
        skill.ProjectileSourcePoints["Invalid"] = new[] { float.NaN, 0f, 0f };
        try { skill.Validate(); throw new Exception("非法出手点未拒绝"); }
        catch (ArgumentException) { }
        Console.WriteLine("SKILL_POINT_PASS: actual role, yaw, star scale, fallback, invalid point");
    }
}
