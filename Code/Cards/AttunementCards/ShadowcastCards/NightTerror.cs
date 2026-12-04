using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class NightTerror : Shadowcast
{
    private const int BaseCost = 3;
    private const int PowerAmount = 1;

    protected NightTerror() : base(BaseCost, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Ethereal
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<NightTerrorPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<NightTerrorPower>(choiceContext, Owner.Creature, PowerAmount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }

}
