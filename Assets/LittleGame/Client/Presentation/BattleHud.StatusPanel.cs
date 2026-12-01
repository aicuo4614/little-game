using System;
using System.Collections.Generic;
using System.Linq;
using LittleGame.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace LittleGame.Client
{
    public sealed partial class BattleHud
    {
        /// <summary>关卡进度、人口、羁绊与伤害统计，读取规则层数据。</summary>
        private sealed class StatusPanel : ModulePanelBase
        {
            private readonly BattleHud hud;
            private readonly List<Image> waveNodes = new List<Image>();
            private readonly List<Image> waveOutlines = new List<Image>();
            private readonly List<Image> populationSlots = new List<Image>();
            private readonly List<HudTarget> panelTargets = new List<HudTarget>();
            private readonly List<HudTarget> synergyTargets = new List<HudTarget>();
            private readonly List<RectTransform> synergyTiles = new List<RectTransform>();
            private readonly List<Image> synergyIcons = new List<Image>();
            private readonly List<Text> synergyNames = new List<Text>();
            private readonly List<Text> synergyCounts = new List<Text>();
            private readonly List<Image[]> synergyDots = new List<Image[]>();
            private readonly List<IGrouping<(UnitRace?, UnitJob?), SynergyDefinition>> synergyGroups = new List<IGrouping<(UnitRace?, UnitJob?), SynergyDefinition>>();
            private readonly List<RectTransform> damageRows = new List<RectTransform>();
            private readonly List<Image> portraits = new List<Image>();
            private readonly List<Text> stars = new List<Text>();
            private readonly List<Text> damageValues = new List<Text>();
            private readonly List<RectTransform> bars = new List<RectTransform>();
            private Sprite circle;
            public void DisposeVisuals()
            {
                if (circle != null) { UnityEngine.Object.Destroy(circle.texture); UnityEngine.Object.Destroy(circle); }
            }
            private Image progress;
            private RectTransform goldWallet;
            private Text goldText, waveCaption;
            private int lastGold = int.MinValue, lastWave = -1;
            private Text popText, instruction, phaseLabel, waveTab, runTab, emptyDamage, damageTitle;
            private RectTransform instructionRoot, damageRoot;
            private Image waveTabFill, runTabFill;
            private bool total;
            private float nextRefresh;
            private BattleSession lastSession;
            private RunPhase lastPhase = (RunPhase)(-1);

            public StatusPanel(BattleHud hud) { this.hud = hud; }
            private const float DamageScale = .70710678f;
            private const float DamageWidth = .44f * DamageScale;
            private const float DamageRight = .96f;
            private static readonly Color Dim = new Color(.34f, .37f, .44f);
            private const float StatusTop = HeaderBottom - .008f;

            protected override void OnInit()
            {
                hud.Label(Root, "遗迹庭院", new Rect(.19f, .947f, .62f, .046f), 28, WarmPaper, true);
                hud.Panel(Root, "WaveTrack", new Rect(.07f, .912f, .86f, .004f), Dim);
                progress = hud.Panel(Root, "WaveProgress", new Rect(.07f, .912f, .86f, .004f), CombatUiSkin.Gold).GetComponent<Image>();
                progress.type = Image.Type.Filled;
                progress.fillMethod = Image.FillMethod.Horizontal;
                var circleTexture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
                for (int y = 0; y < 64; y++)
                    for (int x = 0; x < 64; x++)
                        circleTexture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(31.5f - Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)))));
                circleTexture.Apply();
                circle = Sprite.Create(circleTexture, new Rect(0, 0, 64, 64), Vector2.one * .5f);
                progress.sprite = circle;
                for (int i = 0; i < BattleDefinitions.TotalWaves; i++)
                {
                    bool boss = BattleDefinitions.IsBoss(i + 1);
                    float w = boss ? .062f : .035f;
                    var node = hud.Panel(Root, "WaveNode_" + (i + 1), new Rect(.07f + i * .86f / Math.Max(1, BattleDefinitions.TotalWaves - 1) - w / 2, .914f - w * .28125f, w, w * .5625f), Color.white);
                    var image = node.GetComponent<Image>(); image.sprite = circle;
                    waveNodes.Add(image);
                    waveOutlines.Add(hud.CreateRingImage(node, "CurrentWave", new Rect(-.12f, -.12f, 1.24f, 1.24f), CombatUiSkin.Gold, 1));
                    if (boss) hud.Icon(node, "Boss", new Rect(.18f, .18f, .64f, .64f));
                }
                hud.Icon(Root, "Population", new Rect(.345f, .864f, .048f, .026f));
                for (int i = 0; i < 9; i++) populationSlots.Add(hud.Panel(Root, "Population_" + i, new Rect(.49f + i * .012f, .872f, .006f, .010f), Dim).GetComponent<Image>());
                popText = hud.Label(Root, "", new Rect(.405f, .862f, .070f, .03f), 17, WarmPaper, true, TextAnchor.MiddleLeft);
                goldWallet = hud.Panel(Root, "GoldWallet", new Rect(.047f, .860f, .206f, .034f), Color.white);
                hud.Icon(goldWallet, "GoldCoin", new Rect(.13f, .20f, .18f, .60f), CombatUiSkin.Gold);
                goldText = hud.Label(goldWallet, "", new Rect(.39f, .12f, .48f, .76f), 18, WarmPaper, true, TextAnchor.MiddleLeft);
                var wavePill = hud.Panel(Root, "WaveCaption", new Rect(.716f, .861f, .236f, .033f), Color.white);
                CombatUiSkin.Decorate(wavePill, "ButtonDark", Color.white, true, 4);
                waveCaption = hud.Label(wavePill, "", new Rect(.04f, .1f, .92f, .80f), 14, WarmPaper, true);
                instructionRoot = hud.Panel(Root, "PreparationHint", hud.BottomRect(.065f, .428f, .68f, .049f), Navy);
                instruction = hud.Label(instructionRoot, "", new Rect(.025f, .07f, .95f, .86f), 14, WarmPaper);
                phaseLabel = hud.Text(Root, "", new Rect(.06f, .296f, .44f, .026f), 14, TextAnchor.MiddleLeft, CombatUiSkin.Gold);

                synergyGroups.AddRange(BattleTables.Current.Synergies.GroupBy(s => (s.Race, s.Job)));
                int capacity = Math.Max(8, synergyGroups.Count);
                for (int i = 0; i < capacity; i++)
                {
                    var tile = hud.Panel(Root, "Synergy_" + i, new Rect(0, 0, .085f, .0478125f), Color.white);
                    CombatUiSkin.Decorate(tile, "CardBack", new Color(.20f, .17f, .26f));
                    synergyTiles.Add(tile);
                    synergyTargets.Add(new HudTarget { Id = "synergy_" + i, Rect = tile });
                    synergyIcons.Add(hud.Icon(tile, "Shield", new Rect(.075f, .23f, .39f, .56f)));
                    synergyNames.Add(hud.Label(tile, "", new Rect(.49f, .52f, .48f, .32f), 12, WarmPaper, true, TextAnchor.MiddleLeft));
                    synergyCounts.Add(hud.Label(tile, "", new Rect(.49f, .22f, .48f, .28f), 13, WarmPaper, true, TextAnchor.MiddleLeft));
                    var dots = new Image[2];
                    for (int d = 0; d < 2; d++)
                    {
                        dots[d] = hud.Panel(tile, "Tier_" + d, new Rect(.20f + d * .11f, .105f, .064f, .082f), Dim).GetComponent<Image>();
                        dots[d].sprite = circle;
                    }
                    synergyDots.Add(dots);
                    tile.gameObject.SetActive(false);
                }
                damageRoot = hud.Panel(Root, "DamageStatistics", new Rect(DamageRight - DamageWidth, HeaderBottom - .215f * DamageScale, DamageWidth, .215f * DamageScale), Color.white);
                CombatUiSkin.Decorate(damageRoot, "Panel", Color.white, true, 5);
                damageTitle = hud.Label(damageRoot, "伤害统计", new Rect(.06f, .83f, .45f, .12f), 12, WarmPaper, true, TextAnchor.MiddleLeft);
                waveTabFill = hud.Panel(damageRoot, "WaveActive", new Rect(.53f, .83f, .19f, .12f), Color.clear).GetComponent<Image>();
                runTabFill = hud.Panel(damageRoot, "RunActive", new Rect(.75f, .83f, .19f, .12f), Color.clear).GetComponent<Image>();
                waveTab = hud.Label(damageRoot, "本波", new Rect(.53f, .83f, .19f, .12f), 11, WarmPaper, true);
                runTab = hud.Label(damageRoot, "本局", new Rect(.75f, .83f, .19f, .12f), 11, WarmPaper, true);
                panelTargets.Add(new HudTarget { Id = "damage_wave", Rect = hud.Panel(damageRoot, "WaveTabHit", new Rect(.53f, 0, .20f, .1f), Color.clear), Click = () => { total = false; nextRefresh = 0; } });
                panelTargets.Add(new HudTarget { Id = "damage_run", Rect = hud.Panel(damageRoot, "RunTabHit", new Rect(.75f, 0, .20f, .1f), Color.clear), Click = () => { total = true; nextRefresh = 0; } });
                emptyDamage = hud.Text(damageRoot, "开战后记录伤害", new Rect(.08f, .27f, .84f, .35f), 10, TextAnchor.MiddleCenter, CombatUiSkin.Paper);
                for (int i = 0; i < 8; i++)
                {
                    var row = hud.Panel(damageRoot, "DamageRow_" + i, new Rect(.05f, .05f, .9f, .16f), Color.clear);
                    damageRows.Add(row);
                    portraits.Add(hud.Icon(row, "Helmet", new Rect(0, 0, .23f, 1)));
                    stars.Add(hud.Text(row, "", new Rect(.27f, .32f, .4f, .68f), 9, TextAnchor.MiddleLeft, CombatUiSkin.Gold));
                    damageValues.Add(hud.Label(row, "", new Rect(.56f, .28f, .44f, .69f), 11, WarmPaper, false, TextAnchor.MiddleRight));
                    hud.Panel(row, "DamageTrack", new Rect(.27f, .16f, .73f, .23f), Dim);
                    bars.Add(hud.Panel(row, "DamageBar", new Rect(.27f, .16f, .73f, .23f), new Color(.97f, .62f, .25f)));
                }
                ApplySkin();
            }

            public void ApplySkin()
            {
                hud.Skin(goldWallet, Surface.Bronze);
                hud.Skin(damageRoot, Surface.Navy, .95f);
                instructionRoot.GetComponent<Image>().color = new Color(Navy.r, Navy.g, Navy.b, .55f);
                foreach (var tile in synergyTiles) hud.Skin(tile, Surface.Navy, .90f);
            }

            public object Snapshot() => new
            {
                damageScope = total ? "run" : "wave",
                layout = new
                {
                    headerBottom = HeaderBottom,
                    damageTop = damageRoot.anchorMax.y,
                    damageWidth = DamageWidth,
                    damageAreaRatio = DamageScale * DamageScale,
                    synergyTop = synergyTiles.Where(tile => tile.gameObject.activeSelf).Select(tile => tile.anchorMax.y).DefaultIfEmpty(HeaderBottom).Max()
                },
                damageRows = damageRows.Select((row, i) => new { visible = row.gameObject.activeSelf, hero = portraits[i].sprite != null ? portraits[i].sprite.name : null, value = damageValues[i].text }),
                synergies = synergyTiles.Select((tile, i) => new { visible = tile.gameObject.activeSelf, count = synergyCounts[i].text }),
                progress = progress.fillAmount,
                population = popText.text
            };

            public void RegisterTargets() { hud.targets.AddRange(panelTargets); hud.targets.AddRange(synergyTargets.Where(t => t.Rect.gameObject.activeSelf)); }

            public void Tick(BattleSession session)
            {
                if (!IsOpened) return;
                if (session != lastSession) { total = false; nextRefresh = 0; lastSession = session; }
                if (session.Phase != lastPhase) { nextRefresh = 0; lastPhase = session.Phase; }
                if (lastGold != session.Gold) { lastGold = session.Gold; goldText.text = lastGold.ToString(); }
                if (lastWave != session.Wave) { lastWave = session.Wave; waveCaption.text = "第 " + lastWave + " / " + BattleDefinitions.TotalWaves + " 波"; }
                bool preparation = session.Phase == RunPhase.Preparation;
                instructionRoot.gameObject.SetActive(preparation);
                var selected = session.Troops.FirstOrDefault(t => t.Id == hud.Selected);
                if (preparation && Time.unscaledTime >= nextRefresh)
                    instruction.text = hud.reserveDropHighlighted ? "松手召回至候补" : selected != null ? selected.Definition.Name + " · " + string.Join(" / ", selected.Definition.Skills.Take(selected.Star).Where(s => s != null).Select(s => s.Name)) : "拖动或双击候补上阵";
                phaseLabel.text = preparation ? "" : session.Phase == RunPhase.Reward ? "远征奖励" : "";
                int cleared = session.Wave - 1;
                if (session.Phase == RunPhase.WaveResult || session.Phase == RunPhase.Reward || session.Phase == RunPhase.Won) cleared = session.Wave;
                progress.fillAmount = Mathf.Max(0, cleared - 1f) / Math.Max(1, waveNodes.Count - 1);
                for (int i = 0; i < waveNodes.Count; i++)
                {
                    var nodeRect = waveNodes[i].rectTransform;
                    float halfHeight = (nodeRect.anchorMax.x - nodeRect.anchorMin.x) * Root.rect.width / Mathf.Max(1, Root.rect.height) * .5f;
                    nodeRect.anchorMin = new Vector2(nodeRect.anchorMin.x, .914f - halfHeight);
                    nodeRect.anchorMax = new Vector2(nodeRect.anchorMax.x, .914f + halfHeight);
                    waveNodes[i].color = i < cleared ? CombatUiSkin.Gold : Dim;
                    waveOutlines[i].gameObject.SetActive(i == session.Wave - 1 && i >= cleared);
                }
                if (Time.unscaledTime >= nextRefresh) popText.text = session.DeployedCount + "/" + session.MaxDeployed;
                for (int i = 0; i < populationSlots.Count; i++)
                {
                    populationSlots[i].gameObject.SetActive(i < session.MaxDeployed);
                    populationSlots[i].color = i < session.DeployedCount ? CombatUiSkin.Gold : Dim;
                }
                if (Time.unscaledTime < nextRefresh) return;
                nextRefresh = Time.unscaledTime + .5f;
                RefreshSynergies(session);
                RefreshDamage(session);
            }

            private void RefreshSynergies(BattleSession session)
            {
                var heroes = session.Troops.Where(t => t.Deployed).GroupBy(t => t.Identity).Select(g => g.First().Definition).ToArray();
                int visible = 0;
                foreach (var group in synergyGroups)
                {
                    int count = heroes.Count(u => group.First().Matches(u));
                    if (count == 0) continue;
                    var thresholds = group.Select(s => s.Count).Distinct().OrderBy(n => n).ToArray();
                    int next = thresholds.FirstOrDefault(n => n > count);
                    if (next == 0) next = thresholds.Last();
                    var tile = synergyTiles[visible];
                    var race = group.Key.Item1; var job = group.Key.Item2;
                    synergyTargets[visible].Click = () => hud.ShowSynergyTip(race, job);
                    tile.gameObject.SetActive(true);
                    float tileHeight = .086f * hud.HudRatio;
                    float top = StatusTop - visible / 4 * (tileHeight + .011f * hud.HudRatio);
                    float x = .032f + visible % 4 * .15f;
                    SetArea(tile, new Rect(x, top - tileHeight, .137f, tileHeight));
                    synergyNames[visible].text = race.HasValue ? (race == UnitRace.Human ? "人类" : "亡灵") : BattleDefinitions.Name((TroopKind)job.Value);
                    synergyNames[visible].color = count >= thresholds[0] ? WarmPaper : SecondaryInk;
                    synergyCounts[visible].text = count + "/" + next;
                    synergyCounts[visible].color = count >= thresholds[0] ? CombatUiSkin.Gold : new Color(.65f, .67f, .70f);
                    var frame = tile.Find("ArtworkFrame").GetComponent<Image>();
                    frame.color = count >= thresholds[0] ? Color.white : new Color(.45f, .43f, .40f);
                    string key = group.Key.Item1.HasValue ? (group.Key.Item1 == UnitRace.Human ? "Human" : "Undead") : CombatUiSkin.TroopIcon((int)group.Key.Item2.Value);
                    synergyIcons[visible].sprite = CombatUiSkin.Sprite(key);
                    synergyIcons[visible].color = count >= thresholds[0] ? Color.white : new Color(.55f, .55f, .6f);
                    for (int d = 0; d < 2; d++)
                    {
                        synergyDots[visible][d].gameObject.SetActive(d < thresholds.Length);
                        synergyDots[visible][d].color = d < thresholds.Length && count >= thresholds[d] ? CombatUiSkin.Gold : Dim;
                    }
                    visible++;
                }
                for (int i = visible; i < synergyTiles.Count; i++) synergyTiles[i].gameObject.SetActive(false);
                hud.targets.RemoveAll(t => t.Id.StartsWith("synergy_"));
                hud.targets.AddRange(synergyTargets.Where(t => t.Rect.gameObject.activeSelf));
            }

            private void RefreshDamage(BattleSession session)
            {
                waveTab.color = total ? SecondaryInk : GoldButtonInk;
                runTab.color = total ? GoldButtonInk : SecondaryInk;
                waveTabFill.color = total ? Color.clear : CombatUiSkin.Gold;
                runTabFill.color = total ? CombatUiSkin.Gold : Color.clear;
                var rows = session.DamageStatistics.Where(r => total || r.WaveDamage > 0).OrderByDescending(r => total ? r.TotalDamage : r.WaveDamage).ThenBy(r => r.HeroId).Take(8).ToArray();
                emptyDamage.gameObject.SetActive(rows.Length == 0);
                float height = (.103f + Math.Max(1, rows.Length) * .0693f) * hud.HudRatio * DamageScale;
                damageRoot.anchorMin = new Vector2(DamageRight - DamageWidth, StatusTop - height);
                damageRoot.anchorMax = new Vector2(.96f, StatusTop);
                foreach (var tab in panelTargets)
                {
                    tab.Rect.anchorMin = new Vector2(tab.Rect.anchorMin.x, 1f - .084f * hud.HudRatio / height);
                    tab.Rect.anchorMax = new Vector2(tab.Rect.anchorMax.x, 1f);
                }
                for (int tabIndex = 0; tabIndex < 2; tabIndex++)
                {
                    var label = tabIndex == 0 ? waveTab : runTab;
                    label.rectTransform.anchorMin = new Vector2(label.rectTransform.anchorMin.x, 1f - .064f * hud.HudRatio * DamageScale / height);
                    label.rectTransform.anchorMax = new Vector2(label.rectTransform.anchorMax.x, 1f - .019f * hud.HudRatio * DamageScale / height);
                    var fill = (tabIndex == 0 ? waveTabFill : runTabFill).rectTransform;
                    fill.anchorMin = label.rectTransform.anchorMin;
                    fill.anchorMax = label.rectTransform.anchorMax;
                }
                var title = damageTitle;
                title.rectTransform.anchorMin = new Vector2(.06f, 1f - .064f * hud.HudRatio * DamageScale / height);
                title.rectTransform.anchorMax = new Vector2(.50f, 1f - .019f * hud.HudRatio * DamageScale / height);
                float maximum = rows.Length == 0 ? 1 : Math.Max(1, total ? rows[0].TotalDamage : rows[0].WaveDamage);
                for (int i = 0; i < damageRows.Count; i++)
                {
                    damageRows[i].gameObject.SetActive(i < rows.Length);
                    if (i >= rows.Length) continue;
                    float rowHeight = .056f * hud.HudRatio * DamageScale / height;
                    damageRows[i].anchorMin = new Vector2(.05f, 1f - (.084f + i * .0693f) * hud.HudRatio * DamageScale / height - rowHeight);
                    damageRows[i].anchorMax = damageRows[i].anchorMin + new Vector2(.90f, rowHeight);
                    var record = rows[i];
                    portraits[i].sprite = CombatUiSkin.Portrait(record.HeroId);
                    stars[i].text = new string('★', Math.Max(record.Star, session.Troops.Where(t => t.Identity == record.HeroId).Select(t => t.Star).DefaultIfEmpty(1).Max()));
                    float amount = total ? record.TotalDamage : record.WaveDamage;
                    damageValues[i].text = Mathf.FloorToInt(amount).ToString("N0");
                    bars[i].anchorMax = new Vector2(.27f + .73f * amount / maximum, .39f);
                }
            }
        }
    }
}
