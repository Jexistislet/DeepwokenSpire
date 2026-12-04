using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace DeepwokenSpire.Code.Cards.TalentCards.AlleyCat;

public abstract class EnduranceRunner : Talent
{
    private const int BaseCost = 0;
    private const int BaseEnergy = 1;

    protected EnduranceRunner() : base(BaseCost, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/boots.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(BaseEnergy)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        EnergyHoverTip
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
