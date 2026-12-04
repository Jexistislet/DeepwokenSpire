using DeepwokenSpire.Code.Cards;
using DeepwokenSpire.Code.Cards.CharacterCards.ContractorCards;
using DeepwokenSpire.Code.Cards.OathCards.Contractor;
using DeepwokenSpire.Code.Cards.WeaponCards;
using DeepwokenSpire.Code.Pools;
using DeepwokenSpire.Code.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Characters;

[RegisterCharacter]
public sealed class Contractor : Characters<ContractorCardPool>
{
    public override Color NameColor => new("AA0000");
    public override Color MapDrawingColor => new("AA0000");
    protected override IEnumerable<RelicModel> LocalStartingRelics => [ModelDb.Relic<ContractorRelic>()];
    protected override IEnumerable<CardModel> LocalStartingDeck =>
    [
        ModelDb.Card<DeepwokenJudgement>(),
        ModelDb.Card<LordsSlice>(),
        ModelDb.Card<Equalizer>(),
        ModelDb.Card<Deepspindle>(),
        ModelDb.Card<PalaceTachi>(),
        ModelDb.Card<ContractorStrike>(),
        ModelDb.Card<ContractorStrike>(),
        ModelDb.Card<ContractorDefend>(),
        ModelDb.Card<ContractorDefend>(),
        ModelDb.Card<ContractorDefend>(),
        ModelDb.Card<TestCard>()
    ];
}
