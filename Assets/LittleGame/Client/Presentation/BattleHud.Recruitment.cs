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
        private const float RecruitButtonX = .894f, RecruitButtonWidth = .145f;
        private float RecruitButtonY => ReserveArea.yMax + RecruitButtonHeight * .5f + .021f * HudRatio;
        private float RecruitButtonHeight => RecruitButtonWidth * HudRatio;
        private Image recruitmentShade;
        private Text startButtonTitle;
        private CanvasGroup recruitmentGroup;
        private readonly CanvasGroup[] recruitmentCards = new CanvasGroup[3];
        public bool RecruitmentBlocksWorld => recruitmentOpen || recruitmentVisibility > 0f;

        public void SetRecruitmentOpen(bool open)
        {
            if (open && !app.Session.CanUseRecruitment) return;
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
            if (!s.CanUseRecruitment && RecruitmentBlocksWorld)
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
            CombatUiSkin.Decorate(tile, sprite, tint ?? Color.white, true, sprite.StartsWith("Button") ? 2.5f : 5f);
            if (action != null) targets.Add(new HudTarget { Id = id, Rect = tile, Click = action });
            return tile;
        }

        private void BuildPreparationTiles(BattleSession s)
        {
            ObserveRecruitment(s);
            bool preparation = s.Phase == RunPhase.Preparation;
            bool canRecruit = s.CanUseRecruitment;
            var reserveTile = RecruitTile(dynamic, "ReserveArmyTile", ReserveArea, "Panel", null);
            Skin(reserveTile, Surface.Bronze);
            reserveDropBg = Panel(reserveTile, "RecallHighlight", new Rect(.013f, .07f, .974f, .86f), Color.clear).GetComponent<Image>();
            SetReserveDropHighlight(reserveDropHighlighted);
            var reserves = s.Troops.Where(t => !t.Deployed).ToArray();
            Label(reserveTile, "候补军团", new Rect(.027f, .51f, .167f, .26f), 16, WarmPaper, true);
            Label(reserveTile, reserves.Length + "/6", new Rect(.027f, .20f, .167f, .29f), 18, CombatUiSkin.Gold, true);
            for (int slot = 0; slot < 6; slot++)
            {
                float x = .218f + slot * .126f;
                var card = RecruitTile(reserveTile, "ReserveSlot_" + slot, new Rect(x, .13f, .111f, .74f), "CardBack", null);
                Skin(card, Surface.Slot);
                reserveSlotRects[slot] = card;
                if (slot >= reserves.Length)
                {
                    Label(card, "+", new Rect(.12f, .10f, .76f, .80f), 24, new Color(.68f, .52f, .40f), true);
                    continue;
                }

                var unit = reserves[slot];
                if (preparation) targets.Add(new HudTarget { Id = "unit_" + unit.Id, Rect = card, UnitId = unit.Id, Click = () => Select(unit.Id) });
                Icon(card, "Helmet", new Rect(.11f, .18f, .78f, .68f)).sprite = CombatUiSkin.Portrait(unit.Identity);
                Label(card, new string('★', unit.Star), new Rect(.10f, .71f, .80f, .22f), 12, CombatUiSkin.Gold, true, TextAnchor.MiddleLeft);
                Panel(card, "HealthTrack", new Rect(.12f, .09f, .76f, .055f), new Color(.10f, .07f, .07f));
                Panel(card, "Health", new Rect(.12f, .09f, .76f * Mathf.Clamp01(unit.Hp / unit.MaxHp), .055f), new Color(.37f, .82f, .51f));
                if (s.CanMerge(unit)) UpgradeBadge(card);
            }

            float diameterY = RecruitButtonHeight;
            recruitmentButton = RecruitTile(dynamic, "recruit_open", new Rect(RecruitButtonX - RecruitButtonWidth / 2, RecruitButtonY - diameterY / 2, RecruitButtonWidth, diameterY), "RecruitCircle", canRecruit ? () => SetRecruitmentOpen(!recruitmentOpen) : (Action)null, canRecruit ? Color.white : new Color(.65f, .61f, .54f));
            CombatUiSkin.Decorate(recruitmentButton, "RecruitCircle", canRecruit ? Color.white : new Color(.65f, .61f, .54f), false);
            var buttonTarget = targets.LastOrDefault(t => t.Id == "recruit_open");
            if (buttonTarget != null) buttonTarget.Circle = true;
            Icon(recruitmentButton, "Helmet", new Rect(.23f, .38f, .54f, .48f));
            Label(recruitmentButton, "招募", new Rect(.15f, .13f, .70f, .26f), 15, WarmPaper, true);

            bool canBuyExperience = canRecruit && s.MaxDeployed < s.PopulationLimit && s.Gold >= s.Economy["ExperienceCost"] && !s.RecruitBusy;
            var population = RecruitTile(dynamic, "population_buy", PopulationArea, "Panel", canBuyExperience ? () => Submit(new BattleCommand { Kind = CommandKind.BuyPopulationExperience }) : (Action)null, canBuyExperience ? Color.white : new Color(.62f, .62f, .7f));
            Skin(population, Surface.Bronze);
            var ringArea = new Rect(.058f, .18f, .25f, .64f);
            CreateRingImage(population, "PopulationExperienceTrack", ringArea, new Color(.12f, .30f, .39f), 1);
            CreateRingImage(population, "PopulationExperience", ringArea, Experience, s.PopExpNeeded == 0 ? 1f : (float)s.PopExp / s.PopExpNeeded);
            Label(population, s.PopExpNeeded == 0 ? "满" : s.PopExp + "/" + s.PopExpNeeded, new Rect(.058f, .33f, .25f, .34f), 16, WarmPaper, true);
            Label(population, "军团人口 " + s.MaxDeployed + "/" + s.PopulationLimit, new Rect(.35f, .62f, .58f, .26f), 17, WarmPaper, true, TextAnchor.MiddleLeft);
            var populationBuy = Panel(population, "PopulationBuyButton", new Rect(.345f, .26f, .59f, .34f), Color.white);
            CombatUiSkin.Decorate(populationBuy, "ButtonGold", canBuyExperience ? Color.white : new Color(.77f, .70f, .58f), true, 3);
            Label(populationBuy, s.MaxDeployed >= s.PopulationLimit ? "人口已满" : "提升人口 · " + s.Economy["ExperienceCost"] + "金币", new Rect(.04f, .05f, .92f, .86f), 13, GoldButtonInk, true);
            if (s.MaxDeployed < s.PopulationLimit)
                Label(population, "下一级 +1 上阵", new Rect(.35f, .085f, .58f, .15f), 11, WarmPaper, false, TextAnchor.MiddleLeft);

            bool result = s.Phase == RunPhase.WaveResult;
            bool ended = s.Phase == RunPhase.Won || s.Phase == RunPhase.Lost;
            Action startAction = preparation ? () => Submit(new BattleCommand { Kind = CommandKind.StartWave })
                : result ? (Action)null
                : ended ? () => Submit(new BattleCommand { Kind = CommandKind.NewRun, Seed = BattleApplication.FreshSeed() }) : (Action)null;
            string actionId = result ? "next_wave" : ended ? "new_run" : "start_wave";
            bool ready = preparation && s.DeployedCount > 0 && !s.RecruitBusy;
            var start = RecruitTile(dynamic, actionId, StartArea, "BattleBanner", startAction, ready || ended ? Color.white : new Color(.46f, .41f, .46f));
            var bannerTint = ready || ended ? Color.white : new Color(.55f, .47f, .47f);
            FitArtwork(start, "BattleBanner", bannerTint, 2.8f);
            Icon(start, "BattleSwords", new Rect(.075f, .22f, .245f, .58f), ready || ended ? Color.white : new Color(.70f, .62f, .62f));
            string title = preparation ? "开始战斗" : result ? "本波告捷" : ended ? "重新远征" :
                s.Phase == RunPhase.Reward ? "选择奖励" : "交战中";
            startButtonTitle = Label(start, title, new Rect(.327f, .45f, .58f, .35f), 24, ready || ended ? WarmPaper : new Color(.82f, .76f, .74f), true);
            var titleShadow = startButtonTitle.gameObject.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(.26f, .04f, .03f, .9f);
            titleShadow.effectDistance = new Vector2(1, -2);
            string message = preparation && s.DeployedCount == 0 ? "请先招募英雄" : "已上阵 " + s.DeployedCount + "/" + s.MaxDeployed;
            Label(start, message, new Rect(.327f, .26f, .58f, .18f), 13, ready || ended ? WarmPaper : new Color(.79f, .71f, .69f), true);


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
            recruitmentPanel = RecruitTile(dynamic, "shop_surface", ShopArea, "Panel", () => { });
            recruitmentGroup = recruitmentPanel.gameObject.AddComponent<CanvasGroup>();
            // 半透明底衬保留战场阵型可见性，卡片与文字保持清晰。
            Skin(recruitmentPanel, Surface.Navy, .42f, frameDensity: 2.8f);
            // 二层倒角：外缘亮铜、内侧暗槽与上沿反光，保留透明战场底衬。
            var inset = Panel(recruitmentPanel, "ShopInsetRim", new Rect(.012f, .016f, .976f, .968f), Color.clear);
            FitArtwork(inset, "GenFrame", new Color(.48f, .34f, .21f, .65f), 7f);

            Panel(recruitmentPanel, "HeaderLining", new Rect(.012f, .801f, .976f, .187f), new Color(.065f, .12f, .19f, .90f));
            Panel(recruitmentPanel, "HeaderRule", new Rect(.03f, .80f, .94f, .004f), new Color(.71f, .50f, .28f));
            Icon(recruitmentPanel, "Helmet", new Rect(.048f, .827f, .10f, .13f));
            Label(recruitmentPanel, "英雄招募", new Rect(.158f, .825f, .41f, .14f), 26, WarmPaper, true, TextAnchor.MiddleLeft);
            var wallet = RecruitTile(recruitmentPanel, "ShopWallet", new Rect(.61f, .849f, .23f, .095f), "ButtonDark", null);
            Icon(wallet, "GoldCoin", new Rect(.10f, .22f, .22f, .56f), CombatUiSkin.Gold);
            Label(wallet, s.Gold.ToString(), new Rect(.41f, .10f, .49f, .80f), 17, WarmPaper, true, TextAnchor.MiddleLeft);
            var close = RecruitTile(recruitmentPanel, "shop_close", new Rect(.868f, .832f, .092f, .126f), "ButtonDark", () => SetRecruitmentOpen(false));
            Label(close, "×", new Rect(.06f, .04f, .88f, .90f), 25, WarmPaper);

            for (int slot = 0; slot < 3; slot++)
            {
                int index = slot;
                string hero = s.RecruitOffers[slot];
                var card = RecruitTile(recruitmentPanel, "shop_buy_" + slot,
                    new Rect(.048f + slot * .309f, .225f, .286f, .535f), "Card",
                    hero != null && !s.RecruitBusy ? () => Submit(new BattleCommand { Kind = CommandKind.BuyRecruit, Slot = index }) : (Action)null);
                recruitmentCards[slot] = card.gameObject.AddComponent<CanvasGroup>();
                if (hero == null)
                {
                    Skin(card, Surface.Navy, .92f, new Color(.59f, .60f, .64f));
                    Icon(card, "Helmet", new Rect(.29f, .43f, .42f, .30f), new Color(.48f, .49f, .54f));
                    Label(card, "已招募", new Rect(.08f, .25f, .84f, .15f), 17, SecondaryInk, true);
                    continue;
                }

                var unit = BattleTables.Current.Unit(hero);
                var offer = s.Economy.Heroes[hero];
                Color quality = offer.Tier == 3 ? new Color(.87f, .67f, 1f) :
                    offer.Tier == 2 ? new Color(.55f, .86f, 1f) : new Color(.75f, .91f, .78f);
                Color rim = offer.Tier == 3 ? new Color(.83f, .58f, 1f) :
                    offer.Tier == 2 ? new Color(.45f, .87f, 1f) : new Color(.68f, .86f, .68f);
                Skin(card, Surface.Navy, .78f, rim, 4f);
                var well = Panel(card, "PortraitWell", new Rect(.035f, .17f, .93f, .66f), Color.clear);
                FitArtwork(well, "GenSlot", new Color(.55f, .66f, .73f, .55f), 16f);
                Panel(card, "QualityCap", new Rect(.025f, .835f, .95f, .148f), new Color(quality.r * .24f, quality.g * .24f, quality.b * .24f));
                Label(card, new[] { "", "普通", "精锐", "史诗" }[offer.Tier], new Rect(.07f, .854f, .86f, .11f), 14, quality, true);
                Icon(card, "Helmet", new Rect(.14f, .375f, .72f, .455f)).sprite = CombatUiSkin.Portrait(hero);
                Label(card, unit.Name.Replace("持弩骷髅小兵", "骷髅弩手"), new Rect(.035f, .263f, .93f, .125f), 17, WarmPaper, true);
                Label(card, (unit.Race == UnitRace.Human ? "人类" : "亡灵") + " · " + BattleDefinitions.Name((TroopKind)unit.Job),
                    new Rect(.04f, .169f, .92f, .084f), 12, SecondaryInk);
                bool affordable = s.Gold >= offer.Price;
                var price = RecruitTile(card, "RecruitPrice", new Rect(.07f, .035f, .86f, .126f), affordable ? "ButtonGold" : "ButtonDark", null);
                Label(price, offer.Price + " 金币", new Rect(.06f, .06f, .88f, .83f), 14,
                    affordable ? GoldButtonInk : new Color(1f, .65f, .58f), true);
                if (s.CanRecruitUpgrade(hero)) UpgradeBadge(card, true);
            }

            bool canRefresh = !s.RecruitBusy && s.Gold >= s.RecruitRefreshCost;
            var refresh = RecruitTile(recruitmentPanel, "shop_refresh", new Rect(.066f, .066f, .416f, .119f), "ButtonGold",
                () => Submit(new BattleCommand { Kind = CommandKind.RefreshRecruitment }), canRefresh ? Color.white : new Color(.76f, .70f, .60f));
            Label(refresh, s.RecruitBusy ? "英雄揭晓中…" : "刷新 · " + s.RecruitRefreshCost + "金币",
                new Rect(.04f, .06f, .92f, .86f), 17, GoldButtonInk, true);
            var hide = RecruitTile(recruitmentPanel, "shop_hide", new Rect(.518f, .066f, .416f, .119f), "ButtonDark", () => SetRecruitmentOpen(false));
            Label(hide, s.Phase == RunPhase.Fighting ? "收起 · 观战" : "收起 · 去布阵", new Rect(.04f, .06f, .92f, .86f), 17, WarmPaper, true);
            // 新建后立即匹配当前动画帧，避免重建瞬间闪出实心遮罩。
            float t = recruitmentVisibility * recruitmentVisibility * (3 - 2 * recruitmentVisibility);
            ApplyRecruitmentTransition(t);
        }

        private void ApplyRecruitmentTransition(float t)
        {
            if (recruitmentShade != null) recruitmentShade.color = new Color(0, 0, 0, .14f * t);
            if (recruitmentGroup != null) recruitmentGroup.alpha = t;
            if (recruitmentPanel == null) return;
            var modal = ShopArea;
            recruitmentPanel.localScale = Vector3.Lerp(new Vector3(RecruitButtonWidth / modal.width, RecruitButtonHeight / modal.height, 1), Vector3.one, t);
            recruitmentPanel.anchoredPosition = new Vector2((RecruitButtonX - modal.center.x) * root.rect.width, (RecruitButtonY - modal.center.y) * root.rect.height) * (1 - t);
        }

        private object RecruitmentViewSnapshot() => new
        {
            dockAlwaysVisible = true,
            entry = new { shape = "circle", x = RecruitButtonX, y = RecruitButtonY, width = RecruitButtonWidth, height = RecruitButtonHeight, source = "RecruitCircle" },
            transition = new { style = "expand_from_button_return_to_button", openDuration = .32f, closeDuration = .24f, scaleX = recruitmentPanel != null ? recruitmentPanel.localScale.x : 0f, scaleY = recruitmentPanel != null ? recruitmentPanel.localScale.y : 0f, offsetX = recruitmentPanel != null ? recruitmentPanel.anchoredPosition.x : 0f, offsetY = recruitmentPanel != null ? recruitmentPanel.anchoredPosition.y : 0f }, battleControls = "persistent_tiles_no_pause_or_speed",
            startButton = new { style = "crimson_war_banner_crossed_swords", ready = app.Session.Phase == RunPhase.Preparation && app.Session.DeployedCount > 0 && !app.Session.RecruitBusy, pressScale = .96f, title = startButtonTitle != null ? startButtonTitle.text : null, titleVisibleCharacters = startButtonTitle != null ? startButtonTitle.cachedTextGenerator.characterCountVisible : 0 },
            open = recruitmentOpen, visibility = recruitmentVisibility, revealing = app.Session.RecruitBusy,
            shadeAlpha = recruitmentShade != null ? recruitmentShade.color.a : 0f,
            surfaceStyle = "translucent_navy_separate_gold_frame_quality_cards", surfaceAlpha = .42f,
            modal = new { minX = ShopArea.x, minY = ShopArea.y, width = ShopArea.width, height = ShopArea.height },
            reserveTile = new { minX = ReserveArea.x, minY = ReserveArea.y, width = ReserveArea.width, height = ReserveArea.height }
        };
    }
}
