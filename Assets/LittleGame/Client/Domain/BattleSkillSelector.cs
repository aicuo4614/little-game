using System;

namespace LittleGame.Combat
{
    /// <summary>Shared selection for rules and prewarming; specific hero/skill overrides legacy kind bindings.</summary>
    [Serializable]
    public class BattleSkillSelector
    {
        public string UnitKind = "*", Trigger = "BasicAttack", Branch = "", UnitId = "", SkillId = "";
        public int MinStar = 1;

        public int MatchScore(string kind, string trigger, int star, string unitId = "", string skillId = "", string branch = "")
        {
            if ((UnitKind != "*" && UnitKind != kind) || Trigger != trigger || star < MinStar
                || (!string.IsNullOrEmpty(UnitId) && UnitId != unitId)
                || (!string.IsNullOrEmpty(SkillId) && SkillId != skillId)
                || (!string.IsNullOrEmpty(Branch) && Branch != branch)) return -1;
            return (string.IsNullOrEmpty(UnitId) ? 0 : 10000) + (string.IsNullOrEmpty(SkillId) ? 0 : 1000)
                + (UnitKind == "*" ? 0 : 100) + (string.IsNullOrEmpty(Branch) ? 0 : 50) + Math.Max(1, MinStar) * 10;
        }
    }
}
