using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Cards.TalentCards.Butterfly;

public abstract class EvasiveExpert : Talent
{
    private const int BaseCost = 1;
    private const int BaseBuffer = 1;
    private const int UpgradeBuffer = 1;

    protected EvasiveExpert() : base(BaseCost, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/boots.png";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<BufferPower>(BaseBuffer)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<BufferPower>()
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<BufferPower>(choiceContext, Owner.Creature,
            DynamicVars["BufferPower"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade()
    {
        DynamicVars["BufferPower"].UpgradeValueBy(UpgradeBuffer);
    }
}
