using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards.TalentCards.HumanArchitecture;

public abstract class MythicStability : Talent
{
    private const int BaseCost = 0;
    private const int BaseBlock = 5;
    private const int ExtraHits = 1;

    protected MythicStability() : base(BaseCost, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/fist.png";

    protected override bool HasEnergyCostX => true;
    public override bool GainsBlock => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(BaseBlock, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = ResolveEnergyXValue() + ExtraHits;
        for (var i = 0; i < count; i++)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
