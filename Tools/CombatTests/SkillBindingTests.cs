using LittleGame.Combat;

static class SkillBindingTests
{
    public static void Run()
    {
        var legacy = new BattleSkillDefinition { UnitKind = "Archer", Trigger = "Skill", TimelineId = "shared" };
        var ranger = new BattleSkillDefinition { UnitKind = "Archer", Trigger = "Skill", UnitId = "Ranger", SkillId = "Volley", MinStar = 3, TimelineId = "ranger_volley" };
        var minion = new BattleSkillDefinition { UnitKind = "Archer", Trigger = "Skill", UnitId = "Skeleton_Minion", SkillId = "Volley", MinStar = 3, TimelineId = "minion_volley" };
        var definitions = new[] { legacy, ranger, minion };
        string Select(string hero, string skill, int star) => definitions
            .Where(d => d.MatchScore("Archer", "Skill", star, hero, skill) >= 0)
            .OrderByDescending(d => d.MatchScore("Archer", "Skill", star, hero, skill)).First().TimelineId;
        void Check(bool value) { if (!value) throw new Exception("Hero/skill binding leaked or lost fallback"); }
        Check(Select("Ranger", "Volley", 3) == "ranger_volley");
        Check(Select("Skeleton_Minion", "Volley", 3) == "minion_volley");
        Check(Select("Ranger", "PowerShot", 3) == "shared");
        Check(Select("Ranger", "Volley", 2) == "shared");
        Check(Select("Unknown", "Volley", 3) == "shared");
        Check(ranger.Copy().UnitId == "Ranger" && ranger.Copy().SkillId == "Volley");
        Check(ranger.MatchScore("Archer", "BasicAttack", 3, "Ranger", "Volley") < 0);
        Console.WriteLine("SKILL_BINDINGS_PASS: hero isolation, skill isolation, star unlock, legacy fallback, copied selector");
    }
}
