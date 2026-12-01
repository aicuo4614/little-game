using System;
using System.Linq;
using LittleGame.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace LittleGame.Client
{
    public sealed partial class BattleHud
    {
        private bool recruitmentOpen;
        private float recruitmentVisibility;
        private int recruitmentWave = -1, recruitmentSeed, observedShopRevision = -1;
        private RectTransform recruitmentPanel, recruitmentButton;
        private const float RecruitButtonX = .90f, RecruitButtonY = .365f, RecruitButtonWidth = .14f;
        private float RecruitButtonHeight => RecruitButtonWidth * root.rect.width / Mathf.Max(1f, root.rect.height);
        private Image recruitmentShade;
        private Text startButtonTitle;
        private CanvasGroup recruitmentGroup;
        private readonly CanvasGroup[] recruitmentCards = new CanvasGroup[3];
        public bool RecruitmentBlocksWorld => recruitmentOpen || recruitmentVisibility > 0f;

        public void SetRecruitmentOpen(bool open)
        {
            if (open && app.Session.Phase != RunPhase.Preparation) return;
            recruitmentOpen = open;
            Refresh();
        }

        private void ObserveRecruitment(BattleSession s)
        {
            if (s.Phase == RunPhase.Preparation && (recruitmentWave != s.Wave || recruitmentSeed != s.Seed))
            {
                recruitmentWave = s.Wave; recruitmentSeed = s.Seed;
                recruitmentOpen = true; recruitmentVisibility = 0f;
                Refresh();
            }
            if (s.Phase != RunPhase.Preparation && RecruitmentBlocksWorld)
            {
                recruitmentOpen = false; recruitmentVisibility = 0f; Refresh();
            }
            if (observedShopRevision != s.ShopRevision) { observedShopRevision = s.ShopRevision; Refresh(); }
        }

        private void TickRecruitmentPresentation(BattleSession s)
        {
            ObserveRecruitment(s);
            float previous = recruitmentVisibility;
            recruitmentVisibility = Mathf.MoveTowards(recruitmentVisibility, recruitmentOpen ? 1f : 0f, Time.unscaledDeltaTime / (recruitmentOpen ? .32f : .24f));
            if (previous > 0 && recruitmentVisibility == 0) Refresh();
            float t = recruitmentVisibility * recruitmentVisibility * (3 - 2 * recruitmentVisibility);
            ApplyRecruitmentTransition(t);
            float elapsed = s.Economy["RevealMilliseconds"] / 1000f - s.RecruitRevealRemaining;
            for (int slot = 0; slot < recruitmentCards.Length; slot++)
            {
                var card = recruitmentCards[slot]; if (card == null) continue;
                float reveal = s.RecruitBusy ? Mathf.Clamp01((elapsed - slot * .08f) / .3f) : 1f;
                card.alpha = reveal;
                card.transform.localScale = new Vector3(Mathf.Lerp(.2f, 1f, reveal), 1f, 1f);
            }
        }

        private RectTransform RecruitTile(Transform parent, string id, Rect area, string sprite, Action action, Color? tint = null)
        {
            var tile = Panel(parent, id, area, Color.white);
            CombatUiSkin.Decorate(tile, sprite, tint ?? Color.white, true, 5);
            if (action != null) targets.Add(new HudTarget { Id = id, Rect = tile, UiCamera = uiCamera, Click = action });
            return tile;
        }

        private void BuildPreparationTiles(BattleSession s)
        {
            ObserveRecruitment(s);
            bool preparation = s.Phase == RunPhase.Preparation;
            var reserveTile = RecruitTile(dynamic, "ReserveArmyTile", new Rect(.025f, .205f, .95f, .09f), "Panel", null);
            Text(reserveTile, "候补军团\n" + s.Troops.Count(t => !t.Deployed) + "/6", new Rect(.025f, .10f, .17f, .8f), 12, TextAnchor.MiddleCenter, CombatUiSkin.Gold);
            var reserves = s.Troops.Where(t => !t.Deployed).ToArray();
            for (int slot = 0; slot < 6; slot++)
            {
                float x = .205f + slot * .128f;
                var card = RecruitTile(reserveTile, "ReserveSlot_" + slot, new Rect(x, .13f, .118f, .73f), "CardBack", null, new Color(.68f, .65f, .79f));
                reserveSlotRects[slot] = card;
                if (slot >= reserves.Length) { card.GetComponent<Image>().color = new Color(.30f, .27f, .40f); Text(card, "+", new Rect(0, 0, 1, 1), 19, color: new Color(.65f, .6f, .7f)); continue; }
                var unit = reserves[slot];
                if (preparation) targets.Add(new HudTarget { Id = "unit_" + unit.Id, Rect = card, UnitId = unit.Id, UiCamera = uiCamera, Click = () => Select(unit.Id) });
                Icon(card, "Helmet", new Rect(.12f, .31f, .76f, .66f)).sprite = CombatUiSkin.Portrait(unit.Identity);
                Text(card, new string('★', unit.Star), new Rect(.02f, .02f, .96f, .28f), 11, color: CombatUiSkin.Gold);
                // 残血保留在候补，直观显示剩余生命，避免以为召回会治疗。
                Panel(card, "HealthTrack", new Rect(.10f, .28f, .80f, .04f), new Color(.15f, .1f, .2f));
                Panel(card, "Health", new Rect(.10f, .28f, .80f * Mathf.Clamp01(unit.Hp / unit.MaxHp), .04f), new Color(.44f, .8f, .58f));
                if (s.CanMerge(unit)) UpgradeBadge(card);
            }

            float diameterY = RecruitButtonHeight;
            recruitmentButton = RecruitTile(dynamic, "recruit_open", new Rect(RecruitButtonX - RecruitButtonWidth / 2, RecruitButtonY - diameterY / 2, RecruitButtonWidth, diameterY), "RecruitCircle", preparation ? () => SetRecruitmentOpen(!recruitmentOpen) : (Action)null, preparation ? Color.white : new Color(.55f, .55f, .62f));
            CombatUiSkin.Decorate(recruitmentButton, "RecruitCircle", preparation ? Color.white : new Color(.55f, .55f, .62f), false);
            var buttonTarget = targets.LastOrDefault(t => t.Id == "recruit_open");
            if (buttonTarget != null) buttonTarget.Circle = true;
            Icon(recruitmentButton, "Helmet", new Rect(.23f, .38f, .54f, .48f));
            Text(recruitmentButton, "招募", new Rect(.15f, .14f, .70f, .25f), 12, color: CombatUiSkin.Gold);

            bool canBuyExperience = preparation && s.MaxDeployed < s.PopulationLimit && s.Gold >= s.Economy["ExperienceCost"] && !s.RecruitBusy;
            var population = RecruitTile(dynamic, "population_buy", new Rect(.025f, .026f, .465f, .085f), "Panel", canBuyExperience ? () => Submit(new BattleCommand { Kind = CommandKind.BuyPopulationExperience }) : (Action)null, canBuyExperience ? Color.white : new Color(.62f, .62f, .7f));
            CreateRingImage(population, "PopulationExperienceTrack", new Rect(.055f, .18f, .22f, .64f), new Color(.38f, .34f, .45f), 1);
            CreateRingImage(population, "PopulationExperience", new Rect(.055f, .18f, .22f, .64f), CombatUiSkin.Gold, s.PopExpNeeded == 0 ? 1f : (float)s.PopExp / s.PopExpNeeded);
            Text(population, s.PopExpNeeded == 0 ? "满" : s.PopExp + "/" + s.PopExpNeeded, new Rect(.065f, .31f, .20f, .30f), 10, color: CombatUiSkin.Gold);
            Text(population, "军团人口 " + s.MaxDeployed + "/" + s.PopulationLimit, new Rect(.30f, .54f, .67f, .37f), 14, TextAnchor.MiddleLeft, CombatUiSkin.Gold);
            var populationBuy = Panel(population, "PopulationBuyButton", new Rect(.30f, .27f, .65f, .27f), Color.white);
            CombatUiSkin.Decorate(populationBuy, "ButtonGold", canBuyExperience ? Color.white : new Color(.52f, .52f, .57f));
            Text(populationBuy, s.MaxDeployed >= s.PopulationLimit ? "人口已满" : "提升人口 · " + s.Economy["ExperienceCost"] + "金币", new Rect(0, 0, 1, 1), 12, color: new Color(.22f, .12f, .04f));
            Text(population, "人口经验", new Rect(.30f, .03f, .67f, .22f), 10, TextAnchor.MiddleLeft, CombatUiSkin.Gold);
            bool result = s.Phase == RunPhase.WaveResult;
            bool ended = s.Phase == RunPhase.Won || s.Phase == RunPhase.Lost;
            Action startAction = preparation ? () => Submit(new BattleCommand { Kind = CommandKind.StartWave })
                : result ? (Action)null
                : ended ? () => Submit(new BattleCommand { Kind = CommandKind.NewRun, Seed = BattleApplication.FreshSeed() }) : (Action)null;
            string actionId = result ? "next_wave" : ended ? "new_run" : "start_wave";
            bool ready = preparation && s.DeployedCount > 0 && !s.RecruitBusy;
            var start = RecruitTile(dynamic, actionId, new Rect(.51f, .026f, .465f, .085f), "BattleBanner", startAction, ready || ended ? Color.white : new Color(.46f, .41f, .46f));
            CombatUiSkin.Decorate(start, "BattleBanner", ready || ended ? Color.white : new Color(.46f, .41f, .46f), true, 4);
            Icon(start, "BattleSwords", new Rect(.07f, .20f, .23f, .66f), ready || ended ? Color.white : new Color(.65f, .61f, .64f));
            var title = Text(start, preparation ? "开始战斗" : result ? "本波告捷" : ended ? "重新远征" : s.Phase == RunPhase.Reward ? "选择奖励" : "交战中", new Rect(.30f, .35f, .61f, .48f), 21, color: ready || ended ? new Color(1f, .94f, .74f) : new Color(.72f, .67f, .70f));
            title.fontStyle = FontStyle.Bold; title.verticalOverflow = VerticalWrapMode.Overflow; title.horizontalOverflow = HorizontalWrapMode.Overflow;
            startButtonTitle = title;
            var titleShadow = title.gameObject.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(.24f, .035f, .04f, .9f); titleShadow.effectDistance = new Vector2(1, -2);
            Text(start, preparation && s.DeployedCount == 0 ? "请先招募英雄" : "已上阵 " + s.DeployedCount + "/" + s.MaxDeployed, new Rect(.30f, .19f, .61f, .24f), 11, color: ready || ended ? new Color(1f, .82f, .56f) : new Color(.65f, .60f, .63f));

            if (RecruitmentBlocksWorld) BuildRecruitmentModal(s);
            if (s.Phase == RunPhase.WaveResult) BuildWaveVictory(s);
            recruitmentButton.SetAsLastSibling();
        }

        private void UpgradeBadge(RectTransform card, bool recruitCard = false)
        {
            var area = recruitCard ? new Rect(.03f, .92f, .94f, .13f) : new Rect(.02f, .76f, .96f, .30f);
            var badge = Panel(card, "UpgradeHint", area, new Color(.38f, .21f, .05f, .98f));
            Text(badge, "可升星", new Rect(0, 0, 1, 1), 11, color: CombatUiSkin.Gold);
        }

        private void BuildRecruitmentModal(BattleSession s)
        {
            var shade = RecruitTile(dynamic, "shop_backdrop", new Rect(0, 0, 1, 1), "Panel", () => SetRecruitmentOpen(false));
            recruitmentShade = shade.GetComponent<Image>(); recruitmentShade.sprite = null; recruitmentShade.type = Image.Type.Simple;
            recruitmentPanel = RecruitTile(dynamic, "shop_surface", new Rect(.07f, .34f, .86f, .395f), "Panel", () => { });
            recruitmentGroup = recruitmentPanel.gameObject.AddComponent<CanvasGroup>();
            // 半透明底衬保留战场阵型可见性，卡片与文字保持清晰。
            recruitmentPanel.GetComponent<Image>().color = new Color(1, 1, 1, .32f);
            Panel(recruitmentPanel, "TranslucentLining", new Rect(.012f, .012f, .976f, .976f), new Color(.075f, .065f, .115f, .42f));
            Panel(recruitmentPanel, "HeaderLining", new Rect(.024f, .795f, .952f, .18f), new Color(.17f, .13f, .22f, .65f));
            Panel(recruitmentPanel, "HeaderRule", new Rect(.045f, .786f, .91f, .003f), new Color(.65f, .48f, .24f));
            Icon(recruitmentPanel, "Helmet", new Rect(.055f, .835f, .085f, .105f));
            Text(recruitmentPanel, "英雄招募", new Rect(.16f, .835f, .43f, .105f), 22, TextAnchor.MiddleLeft, CombatUiSkin.Gold).fontStyle = FontStyle.Bold;
            var wallet = RecruitTile(recruitmentPanel, "ShopWallet", new Rect(.59f, .85f, .23f, .075f), "ButtonDark", null);
            Text(wallet, s.Gold + " 金币", new Rect(0, 0, 1, 1), 14, color: CombatUiSkin.Gold);
            Text(recruitmentPanel, "挑选英雄 · 扩充军团", new Rect(.06f, .72f, .88f, .055f), 12, TextAnchor.MiddleLeft, new Color(.72f, .68f, .8f));
            var close = RecruitTile(recruitmentPanel, "shop_close", new Rect(.855f, .835f, .09f, .105f), "ButtonDark", () => SetRecruitmentOpen(false));
            Text(close, "×", new Rect(0, 0, 1, 1), 22);
            for (int slot = 0; slot < 3; slot++)
            {
                int index = slot; string hero = s.RecruitOffers[slot];
                var card = RecruitTile(recruitmentPanel, "shop_buy_" + slot, new Rect(.055f + slot * .305f, .245f, .28f, .455f), "Card", hero != null && !s.RecruitBusy ? () => Submit(new BattleCommand { Kind = CommandKind.BuyRecruit, Slot = index }) : (Action)null);
                recruitmentCards[slot] = card.gameObject.AddComponent<CanvasGroup>();
                Panel(card, "CardLining", new Rect(.02f, .015f, .96f, .97f), new Color(.13f, .115f, .18f));
                if (hero == null)
                {
                    Icon(card, "Helmet", new Rect(.29f, .45f, .42f, .27f), new Color(.35f, .32f, .42f));
                    Text(card, "已招募", new Rect(.05f, .25f, .9f, .15f), 14, color: new Color(.62f, .58f, .69f));
                    continue;
                }
                var unit = BattleTables.Current.Unit(hero); var offer = s.Economy.Heroes[hero];
                Color quality = offer.Tier == 3 ? new Color(.8f, .58f, 1f) : offer.Tier == 2 ? new Color(.43f, .77f, 1f) : new Color(.65f, .78f, .72f);
                Panel(card, "QualityRule", new Rect(.045f, .962f, .91f, .018f), quality);
                Panel(card, "PortraitWell", new Rect(.055f, .385f, .89f, .45f), new Color(.10f, .085f, .145f));
                Text(card, new[] { "", "普通", "精锐", "史诗" }[offer.Tier], new Rect(.06f, .835f, .88f, .105f), 11, color: quality);
                Icon(card, "Helmet", new Rect(.115f, .39f, .77f, .44f)).sprite = CombatUiSkin.Portrait(hero);
                Text(card, unit.Name.Replace("持弩骷髅小兵", "骷髅弩手"), new Rect(.02f, .265f, .96f, .13f), 13, color: CombatUiSkin.Paper).fontStyle = FontStyle.Bold;
                Text(card, (unit.Race == UnitRace.Human ? "人类" : "亡灵") + " · " + BattleDefinitions.Name((TroopKind)unit.Job), new Rect(.02f, .18f, .96f, .10f), 9, color: new Color(.67f, .63f, .74f));
                bool affordable = s.Gold >= offer.Price;
                var price = RecruitTile(card, "RecruitPrice", new Rect(.07f, .035f, .86f, .14f), affordable ? "ButtonGold" : "ButtonDark", null);
                Text(price, offer.Price + " 金币", new Rect(0, 0, 1, 1), 13, color: affordable ? new Color(.22f, .12f, .04f) : new Color(.92f, .48f, .42f));
                if (s.CanRecruitUpgrade(hero)) UpgradeBadge(card, true);
            }
            bool canRefresh = !s.RecruitBusy && s.Gold >= s.RecruitRefreshCost;
            var refresh = RecruitTile(recruitmentPanel, "shop_refresh", new Rect(.055f, .085f, .43f, .115f), "ButtonGold", () => Submit(new BattleCommand { Kind = CommandKind.RefreshRecruitment }), canRefresh ? Color.white : new Color(.55f, .53f, .58f));
            Text(refresh, s.RecruitBusy ? "英雄揭晓中…" : "刷新 · " + s.RecruitRefreshCost + "金币", new Rect(.02f, 0, .96f, 1), 15, color: new Color(.22f, .12f, .04f));
            var hide = RecruitTile(recruitmentPanel, "shop_hide", new Rect(.515f, .085f, .34f, .115f), "ButtonDark", () => SetRecruitmentOpen(false));
            Text(hide, "收起 · 去布阵", new Rect(.02f, 0, .96f, 1), 15);
            Text(recruitmentPanel, "收起保留本组英雄", new Rect(.06f, .025f, .88f, .04f), 10, color: new Color(.57f, .53f, .64f));
            // 新建后立即匹配当前动画帧，避免重建瞬间闪出实心遮罩。
            float t = recruitmentVisibility * recruitmentVisibility * (3 - 2 * recruitmentVisibility);
            ApplyRecruitmentTransition(t);
        }

        private void ApplyRecruitmentTransition(float t)
        {
            if (recruitmentShade != null) recruitmentShade.color = new Color(0, 0, 0, .14f * t);
            if (recruitmentGroup != null) recruitmentGroup.alpha = t;
            if (recruitmentPanel == null) return;
            recruitmentPanel.localScale = Vector3.Lerp(new Vector3(RecruitButtonWidth / .86f, RecruitButtonHeight / .395f, 1), Vector3.one, t);
            recruitmentPanel.anchoredPosition = new Vector2((RecruitButtonX - .5f) * root.rect.width, (RecruitButtonY - .5375f) * root.rect.height) * (1 - t);
        }

        private object RecruitmentViewSnapshot() => new
        {
            dockAlwaysVisible = true,
            entry = new { shape = "circle", x = RecruitButtonX, y = RecruitButtonY, width = RecruitButtonWidth, height = RecruitButtonHeight, source = "RecruitCircle" },
            transition = new { style = "expand_from_button_return_to_button", openDuration = .32f, closeDuration = .24f, scaleX = recruitmentPanel != null ? recruitmentPanel.localScale.x : 0f, scaleY = recruitmentPanel != null ? recruitmentPanel.localScale.y : 0f, offsetX = recruitmentPanel != null ? recruitmentPanel.anchoredPosition.x : 0f, offsetY = recruitmentPanel != null ? recruitmentPanel.anchoredPosition.y : 0f }, battleControls = "persistent_tiles_no_pause_or_speed",
            startButton = new { style = "crimson_war_banner_crossed_swords", ready = app.Session.Phase == RunPhase.Preparation && app.Session.DeployedCount > 0 && !app.Session.RecruitBusy, pressScale = .96f, title = startButtonTitle != null ? startButtonTitle.text : null, titleVisibleCharacters = startButtonTitle != null ? startButtonTitle.cachedTextGenerator.characterCountVisible : 0 },
            open = recruitmentOpen, visibility = recruitmentVisibility, revealing = app.Session.RecruitBusy,
            shadeAlpha = recruitmentShade != null ? recruitmentShade.color.a : 0f,
            surfaceStyle = "translucent_indigo_material_frame_quality_cards", surfaceAlpha = .42f,
            modal = new { minX = .07f, minY = .34f, width = .86f, height = .395f },
            reserveTile = new { minX = .025f, minY = .205f, width = .95f, height = .09f }
        };
    }
}
