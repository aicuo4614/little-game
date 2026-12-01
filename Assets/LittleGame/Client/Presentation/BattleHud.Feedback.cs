using System;
using System.Linq;
using LittleGame.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace LittleGame.Client
{
    public sealed partial class BattleHud
    {
        private RectTransform floatingTip;
        private string floatingTipKey;
        private Image victoryProgress;
        private CanvasGroup victoryGroup;

        public void HideFloatingTip()
        {
            if (floatingTip != null) Destroy(floatingTip.gameObject);
            floatingTip = null;
            floatingTipKey = null;
        }

        private void ShowSynergyTip(UnitRace? race, UnitJob? job)
        {
            HideFloatingTip();
            var s = app.Session;
            var tiers = BattleTables.Current.Synergies.Where(t => t.Race == race && t.Job == job).OrderBy(t => t.Count).ToArray();
            int count = s.Troops.Where(t => t.Deployed).GroupBy(t => t.Identity).Count(g => tiers[0].Matches(g.First().Definition));
            string title = race.HasValue ? (race == UnitRace.Human ? "人类" : "亡灵") : BattleDefinitions.Name((TroopKind)job.Value);
            floatingTipKey = race?.ToString() ?? job.ToString();
            floatingTip = Panel(root, "FloatingTip", new Rect(.04f, .57f, .77f, .215f), new Color(.075f, .065f, .115f, .97f));
            var outline = floatingTip.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(.64f, .48f, .25f, .8f); outline.effectDistance = new Vector2(1, -1);
            Icon(floatingTip, race.HasValue ? (race == UnitRace.Human ? "Human" : "Undead") : CombatUiSkin.TroopIcon((int)job.Value), new Rect(.045f, .75f, .09f, .18f));
            Text(floatingTip, title + "羁绊", new Rect(.16f, .76f, .52f, .16f), 19, TextAnchor.MiddleLeft, CombatUiSkin.Gold);
            Text(floatingTip, "已上阵 " + count, new Rect(.65f, .76f, .30f, .16f), 12, TextAnchor.MiddleRight, CombatUiSkin.Paper);
            Text(floatingTip, "仅统计上阵的不同英雄", new Rect(.055f, .61f, .9f, .12f), 11, TextAnchor.MiddleLeft, new Color(.60f, .57f, .66f));
            for (int i = 0; i < tiers.Length; i++)
            {
                var tier = tiers[i]; bool achieved = count >= tier.Count;
                float y = .36f - i * .24f;
                var row = Panel(floatingTip, "SynergyTier_" + tier.Count, new Rect(.045f, y, .91f, .21f), achieved ? new Color(.35f, .26f, .12f, .75f) : new Color(.14f, .125f, .18f));
                var color = achieved ? CombatUiSkin.Gold : new Color(.46f, .44f, .51f);
                Text(row, (achieved ? "◆ " : "◇ ") + tier.Count + "/" + tiers.Last().Count, new Rect(.035f, 0, .22f, 1), 14, TextAnchor.MiddleLeft, color);
                Text(row, SynergyEffect(tier), new Rect(.28f, 0, .68f, 1), 13, TextAnchor.MiddleLeft, color);
            }
            Text(floatingTip, "达到的档位高亮 · 同羁绊取最高档", new Rect(.055f, .035f, .9f, .08f), 9, TextAnchor.MiddleLeft, new Color(.60f, .57f, .66f));
        }

        private static string SynergyEffect(SynergyDefinition t)
        {
            string scope = t.Race == UnitRace.Human ? "人类" : t.Race == UnitRace.Undead ? "亡灵" : BattleDefinitions.Name((TroopKind)t.Job.Value);
            string effect = t.Stat == UnitModifier.Attack ? "攻击力" : t.Stat == UnitModifier.Health ? "生命上限" : t.Stat == UnitModifier.Armor ? "护甲" : t.Stat == UnitModifier.Speed ? "攻击速度" : t.Stat == UnitModifier.SkillDamage ? "技能伤害" : "落地攻击力";
            string amount = t.Stat == UnitModifier.Armor ? t.Amount.ToString("0") : (t.Amount * 100).ToString("0") + "%";
            return scope + effect + " +" + amount + (t.Duration > 0 ? "（" + t.Duration.ToString("0") + "秒）" : "");
        }

        private void BuildWaveVictory(BattleSession s)
        {
            var card = Panel(dynamic, "WaveVictory", new Rect(.12f, .48f, .76f, .23f), Color.white);
            CombatUiSkin.Decorate(card, "Panel", Color.white, true, 6);
            victoryGroup = card.gameObject.AddComponent<CanvasGroup>();
            Panel(card, "VictoryLining", new Rect(.015f, .02f, .97f, .96f), new Color(.09f, .075f, .13f, .92f));
            Icon(card, "Shield", new Rect(.42f, .73f, .16f, .22f), CombatUiSkin.Gold);
            Text(card, "—  本 波 告 捷  —", new Rect(.04f, .46f, .92f, .24f), 26, color: CombatUiSkin.Gold).fontStyle = FontStyle.Bold;
            Text(card, "第 " + s.Wave + " / " + BattleDefinitions.TotalWaves + " 波  ·  守住阵线", new Rect(.06f, .30f, .88f, .13f), 13);
            int gold = s.Economy["WaveGold"] + (BattleDefinitions.IsBoss(s.Wave) ? s.Economy["BossBonus"] : 0);
            Text(card, "+" + gold + " 金币     +2 人口经验", new Rect(.06f, .16f, .88f, .12f), 13, color: CombatUiSkin.Gold);
            Panel(card, "AutoAdvanceTrack", new Rect(.1f, .075f, .8f, .012f), new Color(.25f, .21f, .30f));
            victoryProgress = Panel(card, "AutoAdvanceProgress", new Rect(.1f, .075f, .8f, .012f), CombatUiSkin.Gold).GetComponent<Image>();
            Text(card, BattleTables.Current.HasReward(s.Wave) ? "即将领取远征奖励" : "即将推进 · 准备招募", new Rect(.1f, .005f, .8f, .06f), 9);
        }

        private void TickFeedback(BattleSession s)
        {
            if (floatingTip != null && (RecruitmentBlocksWorld || s.Phase == RunPhase.WaveResult || s.Phase == RunPhase.Won || s.Phase == RunPhase.Lost)) HideFloatingTip();
            if (s.Phase != RunPhase.WaveResult || victoryProgress == null) return;
            float progress = 1f - s.WaveVictoryRemaining / s.WaveVictoryDuration;
            victoryProgress.rectTransform.anchorMax = new Vector2(.1f + .8f * progress, .087f);
            victoryGroup.alpha = Mathf.Clamp01(progress * s.WaveVictoryDuration / .18f);
            victoryGroup.transform.localScale = Vector3.one * Mathf.Lerp(.94f, 1, Mathf.Clamp01(progress * s.WaveVictoryDuration / .22f));
        }
    }
}
