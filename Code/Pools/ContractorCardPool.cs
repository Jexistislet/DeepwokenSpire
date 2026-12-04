using Godot;
using MegaCrit.Sts2.Core.Localization;

namespace DeepwokenSpire.Code.Pools;

public sealed class ContractorCardPool : CardPools
{
    public override string Title => new LocString("characters", "DEEPWOKEN_SPIRE_CHARACTER_CONTRACTOR.title").GetFormattedText();
    public override Color DeckEntryCardColor => new("AA0000");
    public override Color EnergyOutlineColor => new("AA0000");
}
