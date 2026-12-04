using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using DeepwokenSpire.Code.Cards.WeaponCards;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.addons.mega_text;
using ModCard = DeepwokenSpire.Code.Cards.Card;

namespace DeepwokenSpire.Code.Patchs;

// 自定义卡牌样式。

[HarmonyPatch]
internal static class CardVisualsPatch
{
    private const int TitleFontSize = 20;
    private const int EnergyIconSize = 18;
    private const float DescriptionBottom = 780;

    private static readonly Vector2I CanvasSize = new(600, 860);
    private static readonly Rect2I BackgroundArea = new(32, 47, 536, 765);
    private static readonly Rect2I IconArea = new(186, 174, 228, 228);
    private static readonly Rect2 TitleArea = new(84, 87, 432, 48);
    private static readonly string[] HiddenNodes = ["%PortraitCanvasGroup", "%PortraitBorder", "%TitleBanner"];
    private static readonly Dictionary<string, Image> Templates = new();
    private static readonly Shader TypePlaqueShader = new()
    {
        Code = """
            shader_type canvas_item;
            uniform vec4 talent_color : source_color;
            void fragment() {
                float shade = dot(COLOR.rgb, vec3(0.299, 0.587, 0.114));
                float shadow = dot(vec3(48.0, 151.0, 157.0) / 255.0, vec3(0.299, 0.587, 0.114));
                COLOR.rgb = clamp(talent_color.rgb + vec3(shade - shadow), vec3(0.0), vec3(1.0));
            }
            """
    };
    private static readonly Dictionary<Color, ShaderMaterial> TypePlaqueMaterials = new();
    private static readonly Dictionary<(string Template, Color Background, string? Artwork, bool IsWeapon), Texture2D> CardTextures = new();
    private static readonly ConditionalWeakTable<Control, Action> OriginalLayouts = new();
    private static readonly Regex EnergyIconTag = new(
        @"\[img\](res://(?:images/packed/sprite_fonts/[^\[\]]+_energy_icon\.png|DeepwokenSpire/images/characters/text_energy\.res))\[/img\]");

    internal static string ImageDirectory { get; set; } = Path.Combine(
        Path.GetDirectoryName(typeof(CardVisualsPatch).Assembly.Location)
            ?? Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!, "mods", "DeepwokenSpire"),
        "Resources", "Images", "Cards");

    internal static string ResizeEnergyIcons(string text) => EnergyIconTag.Replace(text,
        $"[img width={EnergyIconSize} height={EnergyIconSize}]$1[/img]");

    internal static void RestoreLayout(Control card)
    {
        if (!OriginalLayouts.TryGetValue(card, out var restore)) return;
        restore();
        OriginalLayouts.Remove(card);
    }

    internal static Image GetTemplate(string path)
    {
        if (!Templates.TryGetValue(path, out var image))
            Templates[path] = image = ReadImage(path);
        return image;
    }

    public static Texture2D GetTexture(Color background, string template, string? artwork, bool isWeapon)
    {
        background.A = 1;
        var key = (template, background, artwork, isWeapon);
        if (!CardTextures.TryGetValue(key, out var texture))
        {
            using var image = Compose(background, template, artwork, isWeapon);
            CardTextures[key] = texture = ImageTexture.CreateFromImage(image);
        }
        return texture;
    }

    internal static Image Compose(Color background, string template, string? artwork, bool isWeapon)
    {
        var foreground = GetTemplate(template);
        using var icon = artwork is null ? null : ReadImage(artwork);
        if (icon is not null)
        {
            var scale = Math.Min((float)IconArea.Size.X / icon.GetWidth(), (float)IconArea.Size.Y / icon.GetHeight());
            icon.Resize(Math.Max(1, (int)MathF.Round(icon.GetWidth() * scale)),
                Math.Max(1, (int)MathF.Round(icon.GetHeight() * scale)),
                Image.Interpolation.Nearest);
            if (!isWeapon) ColorizeSymbol(icon);
        }
        var canvas = Image.CreateEmpty(CanvasSize.X, CanvasSize.Y, false, Image.Format.Rgba8);
        canvas.Fill(Colors.Transparent);
        background.A = 1;
        canvas.FillRect(BackgroundArea, background);
        canvas.BlendRect(foreground, new Rect2I(Vector2I.Zero, CanvasSize), Vector2I.Zero);
        if (icon is not null)
            canvas.BlendRect(icon, new Rect2I(Vector2I.Zero, icon.GetSize()),
                IconArea.Position + (IconArea.Size - icon.GetSize()) / 2);
        return canvas;
    }

    internal static void ColorizeSymbol(Image icon)
    {
        var size = icon.GetSize();
        var offset = (IconArea.Size - size) / 2;
        var pixels = icon.GetData();
        for (var y = 0; y < size.Y; y++)
        for (var x = 0; x < size.X; x++)
        {
            var t = (float)(IconArea.Size.Y + offset.X + x - offset.Y - y) / (IconArea.Size.X + IconArea.Size.Y);
            var i = (y * size.X + x) * 4;
            pixels[i] = (byte)MathF.Round(98 - 45 * t);
            pixels[i + 1] = (byte)MathF.Round(73 - 29 * t);
            pixels[i + 2] = (byte)MathF.Round(41 - 9 * t);
        }
        icon.SetData(size.X, size.Y, false, Image.Format.Rgba8, pixels);
    }

    public static void ApplyTo(Control card, Color background, string template, string? artwork, bool isWeapon)
    {
        RememberLayout(card);
        var frame = card.GetNode<TextureRect>("%Frame");
        frame.Texture = GetTexture(background, template, artwork, isWeapon);
        frame.Material = null;
        frame.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        frame.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        var height = frame.Size.X * CanvasSize.Y / CanvasSize.X;
        var center = frame.Position + frame.Size / 2;
        frame.Size = new Vector2(frame.Size.X, height);
        frame.Position = center - frame.Size / 2;
        foreach (var name in HiddenNodes)
            card.GetNode<CanvasItem>(name).Visible = false;
        ApplyTextLayout(card);
    }

    internal static void ApplyTextLayout(Control card)
    {
        RememberLayout(card);
        var frame = card.GetNode<TextureRect>("%Frame");
        var scale = Math.Min(frame.Size.X / CanvasSize.X, frame.Size.Y / CanvasSize.Y);
        var origin = frame.Position + (frame.Size - (Vector2)CanvasSize * scale) / 2;
        void Place(Control label, Rect2 area)
        {
            label.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopLeft);
            label.Position = origin + area.Position * scale;
            label.Size = area.Size * scale;
        }

        var title = card.GetNode<Label>("%TitleLabel");
        var description = card.GetNode<RichTextLabel>("%DescriptionLabel");
        var typeLabel = card.GetNode<Label>("%TypeLabel");
        var descriptionText = ResizeEnergyIcons(description.Text);
        if (descriptionText != description.Text)
        {
            if (description is MegaRichTextLabel energyText)
            {
                energyText.SetTextAutoSize(descriptionText);
            }
            else
            {
                description.Text = descriptionText;
            }
        }
        var textSize = typeLabel.GetThemeFontSize("font_size");
        if (description is not MegaRichTextLabel)
            foreach (var name in new[] { "normal_font_size", "bold_font_size", "italics_font_size", "bold_italics_font_size", "mono_font_size" })
                description.AddThemeFontSizeOverride(name, textSize);
        title.AddThemeFontOverride("font", description.GetThemeFont("normal_font"));
        title.AddThemeFontSizeOverride("font_size", TitleFontSize);
        if (title is MegaLabel titleText) titleText.AutoSizeEnabled = false;
        Place(title, TitleArea);
        title.Position = origin + (TitleArea.Position + TitleArea.Size / 2) * scale - title.Size / 2;
        title.ClipText = true;
        title.TextOverrunBehavior = TextServer.OverrunBehavior.NoTrimming;
        title.HorizontalAlignment = HorizontalAlignment.Center;
        title.VerticalAlignment = VerticalAlignment.Center;
        title.AddThemeColorOverride("font_color", Colors.Black);
        title.AddThemeColorOverride("font_outline_color", Colors.White);
        title.AddThemeConstantOverride("outline_size", 1);
        title.AddThemeColorOverride("font_shadow_color", Colors.Transparent);

        var typePlaque = card.GetNode<Control>("%TypePlaque");
        if (card is NCard { Model: ModCard model })
            ApplyTypePlaqueColor(typePlaque, model.Rarity);
        var parent = description.GetParent<Control>();
        var attributes = parent.GetNodeOrNull<RichTextLabel>("CardAttributes");
        if (attributes is null)
        {
            attributes = new RichTextLabel
            {
                Name = "CardAttributes", MouseFilter = Control.MouseFilterEnum.Ignore,
                BbcodeEnabled = true, ScrollActive = false, FitContent = false,
                AutowrapMode = TextServer.AutowrapMode.Off
            };
            parent.AddChild(attributes);
        }
        var font = description.GetThemeFont("normal_font");
        var gap = Math.Max(0, font.GetHeight(textSize) - textSize + description.GetThemeConstant("line_separation"));
        var attributeFont = typeLabel.GetThemeFont("font");
        var attributeHeight = attributeFont.GetHeight(textSize);
        var bottom = origin.Y + DescriptionBottom * scale;
        var attributeTop = bottom - gap - attributeHeight;
        attributes.AddThemeFontOverride("normal_font", attributeFont);
        attributes.AddThemeFontSizeOverride("normal_font_size", textSize);
        foreach (var name in new[] { "default_color", "font_shadow_color", "font_outline_color" })
            attributes.AddThemeColorOverride(name, description.GetThemeColor(name));
        foreach (var name in new[] { "shadow_offset_x", "shadow_offset_y", "shadow_outline_size", "outline_size" })
            attributes.AddThemeConstantOverride(name, description.GetThemeConstant(name));
        attributes.HorizontalAlignment = HorizontalAlignment.Center;
        attributes.VerticalAlignment = VerticalAlignment.Center;

        attributes.Position = new Vector2(origin.X + 75 * scale, attributeTop);
        attributes.Size = new Vector2(450 * scale, attributeHeight);
        var top = (parent.GetGlobalTransform().AffineInverse() * typePlaque.GetGlobalRect().End).Y + gap;
        description.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopLeft);
        description.Position = new Vector2(origin.X + 75 * scale, top);
        description.Size = new Vector2(450 * scale, attributeTop - gap - top);
        description.FitContent = false;
        description.ScrollActive = false;
        description.HorizontalAlignment = HorizontalAlignment.Center;
        description.VerticalAlignment = VerticalAlignment.Center;
        if (description is MegaRichTextLabel richText)
        {
            var changed = richText.MaxFontSize != textSize;
            richText.MinFontSize = Math.Min(richText.MinFontSize, textSize);
            richText.MaxFontSize = textSize;
            richText.AutoSizeEnabled = true;
            if (changed)
            {
                var text = richText.Text;
                richText.Text = "";
                richText.SetTextAutoSize(text);
            }
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(NCard), "Reload")]
    private static void BeforeReload(NCard __instance) => RestoreLayout(__instance);

    [HarmonyPrefix, HarmonyPatch(typeof(NCard), nameof(NCard.OnFreedToPool))]
    private static void BeforeFree(NCard __instance) => RestoreLayout(__instance);

    [HarmonyPostfix, HarmonyPatch(typeof(NCard), "Reload")]
    private static void RefreshArt(NCard __instance)
    {
        if (__instance.Model is not ModCard) return;
        Callable.From(() =>
        {
            if (GodotObject.IsInstanceValid(__instance) && __instance.IsInsideTree() &&
                __instance.Model is ModCard card)
            {
                ApplyTo(__instance, card.BackgroundColor, card.TemplatePath, card.ArtworkPath, card is Weapon);
                RefreshAttributes(__instance, card);
            }
        }).CallDeferred();
    }

    [HarmonyPostfix, HarmonyPatch(typeof(NCard), nameof(NCard.UpdateVisuals))]
    private static void RefreshText(NCard __instance)
    {
        if (__instance.Model is ModCard card && __instance.IsNodeReady())
        {
            ApplyTextLayout(__instance);
            RefreshAttributes(__instance, card);
        }
    }

    private static IEnumerable<string> ThemeOverrides(Control node) => node.GetPropertyList()
        .Select(property => property["name"].AsString())
        .Where(name => name.StartsWith("theme_override_") && name.Contains('/'));

    private static void RememberLayout(Control card)
    {
        if (OriginalLayouts.TryGetValue(card, out _)) return;
        var restore = new List<Action>();
        void Remember(Control node, params string[] properties)
        {
            var values = properties.Select(name => (Name: name, Value: node.Get(name))).ToArray();
            var theme = ThemeOverrides(node).ToDictionary(name => name, name => node.Get(name));
            restore.Add(() =>
            {
                foreach (var name in ThemeOverrides(node))
                    node.Set(name, theme.GetValueOrDefault(name));
                foreach (var value in values) node.Set(value.Name, value.Value);
            });
        }
        var frame = card.GetNode<TextureRect>("%Frame");
        Remember(frame, "position", "size", "texture", "material", "expand_mode", "stretch_mode");
        Remember(card.GetNode<Control>("%TypePlaque"), "material", "self_modulate");
        string[] textProperties = ["anchor_left", "anchor_top", "anchor_right", "anchor_bottom",
            "position", "size", "horizontal_alignment", "vertical_alignment"];
        var title = card.GetNode<Label>("%TitleLabel");
        Remember(title, [.. textProperties, "clip_text", "text_overrun_behavior",
            .. title is MegaLabel ? new[] { "AutoSizeEnabled" } : []]);
        var description = card.GetNode<RichTextLabel>("%DescriptionLabel");
        Remember(description, [.. textProperties, "fit_content", "scroll_active",
            .. description is MegaRichTextLabel ? new[] { "AutoSizeEnabled", "MinFontSize", "MaxFontSize" } : []]);
        foreach (var name in HiddenNodes)
        {
            var node = card.GetNode<CanvasItem>(name);
            var visible = node.Visible;
            restore.Add(() => node.Visible = visible);
        }
        OriginalLayouts.Add(card, () =>
        {
            foreach (var action in restore) action();
            var attributes = description.GetParent().GetNodeOrNull<RichTextLabel>("CardAttributes");
            if (attributes is not null)
            {
                attributes.GetParent().RemoveChild(attributes);
                attributes.QueueFree();
            }
        });
    }

    private static Image ReadImage(string path)
    {
        var image = Image.LoadFromFile(Path.Combine(ImageDirectory, path));
        image.Convert(Image.Format.Rgba8);
        return image;
    }

    internal static void ApplyTypePlaqueColor(Control plaque, CardRarity rarity)
    {
        var color = rarity switch
        {
            CardRarity.Rare => new Color("3A7581"),
            CardRarity.Uncommon => new Color("915E5F"),
            _ => new Color("62615A")
        };
        if (!TypePlaqueMaterials.TryGetValue(color, out var material))
        {
            material = new ShaderMaterial { Shader = TypePlaqueShader };
            material.SetShaderParameter("talent_color", color);
            TypePlaqueMaterials[color] = material;
        }
        plaque.Material = material;
        plaque.SelfModulate = Colors.White;
    }

    private static void RefreshAttributes(NCard node, ModCard card)
    {
        node.GetNode<Control>("%DescriptionLabel").GetParent().GetNode<RichTextLabel>("CardAttributes").Text =
            string.Join(" ", CardKeywordsPatch.VisibleBottomKeywords(card)
                .Select(keyword => new LocString(keyword.TitleTable, keyword.TitleKey).GetFormattedText()));
    }
}
