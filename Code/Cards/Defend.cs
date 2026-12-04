using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards;

public abstract class Defend : Card
{
    private const int BaseCost = 1;
    private const int BaseBlock = 5;
    private const int UpgradeBlock = 3;

    protected Defend() : base(BaseCost, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public override Color BackgroundColor => new("535249");
    public override string ArtworkPath => "Symbols/shield.png";

    public override bool GainsBlock => true;

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(BaseBlock, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UpgradeBlock);
    }
}
