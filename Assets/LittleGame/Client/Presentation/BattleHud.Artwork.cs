using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LittleGame.Client
{
    public sealed partial class BattleHud
    {
        private enum HudArtwork { AssetKit, Generated }
        private enum Surface { Bronze, Navy, Slot }
        private HudArtwork artwork = HudArtwork.Generated;
        private RectTransform header;
        private int layoutWidth, layoutHeight;
        private Rect layoutSafeArea;
        private Vector2 layoutRootSize;

        private void ObserveHudLayout()
        {
            if (layoutWidth == Screen.width && layoutHeight == Screen.height && layoutSafeArea == Screen.safeArea && layoutRootSize == root.rect.size) return;
            layoutWidth = Screen.width; layoutHeight = Screen.height; layoutSafeArea = Screen.safeArea;
            root.anchorMin = new Vector2(layoutSafeArea.xMin / Mathf.Max(1, Screen.width), layoutSafeArea.yMin / Mathf.Max(1, Screen.height));
            root.anchorMax = new Vector2(layoutSafeArea.xMax / Mathf.Max(1, Screen.width), layoutSafeArea.yMax / Mathf.Max(1, Screen.height));
            layoutRootSize = root.rect.size;
            if (reserveDropZone != null) SetArea(reserveDropZone, ReserveArea);
            Refresh();
        }
        private static readonly Color Navy = new Color(.045f, .085f, .135f);
        private static readonly Color SecondaryInk = new Color(.74f, .79f, .84f);
        private static readonly Color WarmPaper = new Color(1f, .91f, .72f);
        private static readonly Color GoldButtonInk = new Color(.23f, .12f, .04f);
        private static readonly Dictionary<string, Sprite> fittedArtwork = new Dictionary<string, Sprite>();
        private float HudRatio => root.rect.width / Mathf.Max(1f, root.rect.height);
        private Rect BottomRect(float x, float y, float width, float height) => new Rect(x, y * HudRatio, width, height * HudRatio);
        private Rect ReserveArea => BottomRect(.025f, .231f, .95f, .178f);
        private Rect PopulationArea => BottomRect(.025f, .032f, .464f, .176f);
        private Rect StartArea => BottomRect(.511f, .032f, .464f, .176f);
        private Rect ShopArea => BottomRect(.065f, .568f, .87f, .70f);
        private static readonly Color Experience = new Color(.13f, .79f, .68f);
        // Visual comparison only; does not touch battle state, RNG, resources or saves.
        public void SetHudArtwork(string mode)
        {
            if (!Enum.TryParse(mode, false, out HudArtwork next) || !Enum.IsDefined(typeof(HudArtwork), next))
                throw new ArgumentException("界面素材方案仅支持AssetKit或Generated");
            artwork = next;
            HideFloatingTip();
            Skin(header, Surface.Navy);
            statusPanel.ApplySkin();
            Refresh();
        }

        private void Skin(RectTransform rect, Surface surface, float alpha = 1f, Color? frameTint = null, float frameDensity = 5.5f)
        {
            bool generated = artwork == HudArtwork.Generated;
            if (surface == Surface.Bronze)
            {
                if (generated) FitArtwork(rect, "GenBronze", Color.white, 6f);
                else CombatUiSkin.Decorate(rect, "KitBronze", Color.white, true, 3);
                return;
            }
            if (surface == Surface.Slot)
            {
                if (generated) FitArtwork(rect, "GenSlot", Color.white, 10f);
                else CombatUiSkin.Decorate(rect, "KitBronze", new Color(.57f, .51f, .46f), true, 3);
                return;
            }

            var image = rect.GetComponent<Image>();
            image.sprite = null;
            image.color = Color.clear;
            var frame = rect.Find("ArtworkFrame") as RectTransform;
            if (frame == null)
            {
                var backing = Panel(rect, "ArtworkBacking", new Rect(0, 0, 1, 1), Color.white);
                backing.offsetMin = Vector2.one;
                backing.offsetMax = -Vector2.one;
                var fill = backing.GetComponent<Image>();
                fill.sprite = GetChamferSprite();
                fill.type = Image.Type.Sliced;
                frame = Panel(rect, "ArtworkFrame", new Rect(0, 0, 1, 1), Color.white);
                backing.SetAsFirstSibling();
                frame.SetSiblingIndex(1);
                var depth = frame.gameObject.AddComponent<Shadow>();
                depth.effectColor = new Color(.025f, .017f, .012f, .85f);
                depth.effectDistance = new Vector2(1.5f, -2.5f);
            }
            rect.Find("ArtworkBacking").GetComponent<Image>().color = new Color(Navy.r, Navy.g, Navy.b, alpha);
            if (generated) FitArtwork(frame, "GenFrame", frameTint ?? Color.white, frameDensity);
            else CombatUiSkin.Decorate(frame, "KitFrame", frameTint ?? new Color(.95f, .76f, .48f), true, 1.5f);
        }

        private static Sprite chamferSprite;

        private static Sprite GetChamferSprite()
        {
            if (chamferSprite != null) return chamferSprite;
            const int size = 12;
            const int corner = 4;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                { name = "HUD Chamfer Mask", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int distance = Mathf.Min(x, size - 1 - x) + Mathf.Min(y, size - 1 - y);
                    texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(distance - corner + 1.5f)));
                }
            }
            texture.Apply(false, true);
            chamferSprite = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f,
                100, 0, SpriteMeshType.FullRect, Vector4.one * corner, false);
            return chamferSprite;
        }

        // Source texels measured against the actual alpha edges. The cropped sprite shares
        // the imported texture. Fixed UI density keeps bevels the same width on tall screens.
        private static void FitArtwork(RectTransform rect, string name, Color tint, float density)
        {
            var image = CombatUiSkin.Decorate(rect, name, tint, true, density);
            if (image.sprite == null) return;
            if (!fittedArtwork.TryGetValue(name, out var fitted) || fitted == null)
            {
                var original = image.sprite;
                Rect crop;
                Vector4 border;
                Vector2 sourceSize;
                switch (name)
                {
                    case "GenBronze":
                        sourceSize = new Vector2(2172, 724);
                        crop = new Rect(17, 43, 2138, 639);
                        border = new Vector4(92, 94, 92, 94);
                        break;
                    case "GenFrame":
                        sourceSize = new Vector2(1448, 1086);
                        crop = new Rect(44, 51, 1361, 984);
                        border = new Vector4(42, 42, 42, 42);
                        break;
                    case "GenSlot":
                        sourceSize = new Vector2(1254, 1254);
                        crop = new Rect(29, 24, 1193, 1195);
                        border = new Vector4(112, 112, 112, 112);
                        break;
                    case "BattleBanner":
                        sourceSize = new Vector2(481, 95);
                        crop = new Rect(0, 10, 481, 85);
                        border = new Vector4(78, 19, 78, 19);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(name), name, "No measured artwork crop");
                }
                var scale = new Vector2(original.rect.width / sourceSize.x, original.rect.height / sourceSize.y);
                crop = new Rect(original.rect.position + Vector2.Scale(crop.position, scale), Vector2.Scale(crop.size, scale));
                border = new Vector4(border.x * scale.x, border.y * scale.y, border.z * scale.x, border.w * scale.y);
                fitted = Sprite.Create(original.texture, crop, Vector2.one * .5f, original.pixelsPerUnit * scale.x, 0, SpriteMeshType.FullRect, border, false);
                fitted.name = name + "_Fitted";
                fittedArtwork[name] = fitted;
            }
            image.sprite = fitted;
        }

        private static void SetArea(RectTransform rect, Rect area)
        {
            rect.anchorMin = area.min;
            rect.anchorMax = area.max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private Text Label(Transform parent, string content, Rect area, int size,
            Color color, bool bold = false, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var label = Text(parent, content, area, size, alignment, color);
            label.alignByGeometry = true;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            return label;
        }

        private object ArtworkSnapshot() => new
        {
            mode = artwork.ToString(), palette = "navy_chestnut_bronze_red_banner_teal_experience",
            source = artwork == HudArtwork.Generated ? "image_gen_separate_nine_slice_panels_with_runtime_text" : "authorized_PELibDemo_sprites_with_UGUI_palette",
            runtimeText = true, bakedPortraits = false, comparisonChangesGameplay = false,
            footerBackdrop = false, recruitSurfaceAlpha = .42f, sliceLayout = "alpha_trimmed_fixed_bevel",
            activeColorSpace = QualitySettings.activeColorSpace.ToString(),
            fittedSprites = fittedArtwork.Select(entry => new { name = entry.Key, crop = new { x = entry.Value.rect.x, y = entry.Value.rect.y, width = entry.Value.rect.width, height = entry.Value.rect.height }, border = new { left = entry.Value.border.x, bottom = entry.Value.border.y, right = entry.Value.border.z, top = entry.Value.border.w } }).ToArray(),
            textDiagnostics = root.GetComponentsInChildren<Text>().Where(t => t.enabled && t.gameObject.activeInHierarchy).Select(t => new { text = t.text, visibleCharacters = t.cachedTextGenerator.characterCountVisible, width = t.rectTransform.rect.width, height = t.rectTransform.rect.height, fontSize = t.fontSize }).ToArray(),
            reserve = new { minX = ReserveArea.x, minY = ReserveArea.y, width = ReserveArea.width, height = ReserveArea.height },
            population = new { minX = PopulationArea.x, minY = PopulationArea.y, width = PopulationArea.width, height = PopulationArea.height },
            start = new { minX = StartArea.x, minY = StartArea.y, width = StartArea.width, height = StartArea.height }
        };
    }
}
