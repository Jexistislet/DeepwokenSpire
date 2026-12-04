using DeepwokenSpire.Code.Powers.TalentPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace DeepwokenSpire.Code.Cards.TalentCards.HumanArchitecture;

public abstract class NotAScratch : Talent
{
    private const int BaseCost = 3;
    private const int PowerAmount = 1;

    protected NotAScratch() : base(BaseCost, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/fist.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Ethereal
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<NotAScratchPower>()
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<NotAScratchPower>(choiceContext, Owner.Creature, PowerAmount, Owner.Creature, this);

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }
}
