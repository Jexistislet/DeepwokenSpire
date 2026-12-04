using System.Text.RegularExpressions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace DeepwokenSpire.Code.Cards;

public abstract class Card : ModCardTemplate
{
    protected Card(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    public abstract Color BackgroundColor { get; }
    public string TemplatePath => CurrentUpgradeLevel >= TalentFrameUpgradeLevel
        ? "Frames/talent_dark.png" : "Frames/mantra_dark.png";
    protected virtual int TalentFrameUpgradeLevel => 1;
    public virtual string? ArtworkPath => null;

    protected IHoverTip CreatePowerTip<TPower>(LocString description, TPower? power = null) where TPower : PowerModel
    {
        foreach (var variable in DynamicVars.Values)
        {
            var copy = variable.Clone();
            if (copy is EnergyVar energy)
                energy.ColorPrefix = EnergyIconHelper.GetPrefix(this);
            description.Add(copy);
        }

        var text = Regex.Replace(description.GetFormattedText(),
            @"\[blue\](?<sign>[+-]?)\[green\](?<value>[^\[]+)\[/green\]\[/blue\]",
            "[green]${sign}${value}[/green]");
        return new HoverTip(power ?? ModelDb.Power<TPower>(), text, isSmart: false);
    }
}
