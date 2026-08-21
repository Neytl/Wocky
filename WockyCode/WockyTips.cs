using Godot;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Wocky.WockyCode;

public class WockyTips
{
        public static IHoverTip RelicHoverTip<T>() where T : RelicModel
        {
            string relicName = typeof(T).Name;
            string key = "WOCKY-" + relicName;
            
            return new HoverTip(new LocString("static_hover_tips", key + ".title"),
                    new LocString("static_hover_tips", key + ".description"),
                    ResourceLoader.Load<Texture2D>($"{MainFile.ResPath}/images/relics/icons/{relicName}.png",
                        null, ResourceLoader.CacheMode.Reuse));
        }
        
        
        /*// Text lives in static_hover_tips.json under {key}.title and {key}.description
    public static IHoverTip Static(string key, string? icon = null) =>
        new HoverTip(new LocString("static_hover_tips", key + ".title"),
            new LocString("static_hover_tips", key + ".description"),
            icon == null
                ? null
                : ResourceLoader.Load<Texture2D>($"{MainFile.ResPath}/images/keywords/{icon}.png",
                    null, ResourceLoader.CacheMode.Reuse));

    // Brew is a Rest Site option rather than a keyword, so the Kit relics that grant it explain it here
    public static IHoverTip Brew => Static("ALCHEMIST-BREW");

    // One header plus a compact row per Mix, the way an Enchanted card lists its enchantments.
    // Four full card tips stack past the screen edge, and one combined tip reads as a wall of
    // text, so each Mix gets its own row with its card-art color as the icon.
    // Built once: LocStrings resolve their text lazily, so caching the tips is locale-safe, and
    // eleven tip providers re-read this on every hover
    private static IHoverTip[]? _mix;

    public static IHoverTip[] Mix => _mix ??=
    [
        Static("ALCHEMIST-MIX"),
        Static("ALCHEMIST-BURSTING_MIX", "mix_bursting"),
        Static("ALCHEMIST-FUMING_MIX", "mix_fuming"),
        Static("ALCHEMIST-SYRUPY_MIX", "mix_syrupy"),
        Static("ALCHEMIST-ZESTY_MIX", "mix_zesty"),
    ];*/
}