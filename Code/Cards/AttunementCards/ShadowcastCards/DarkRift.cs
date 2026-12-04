using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class DarkRift : Shadowcast
{
    private const int BaseCost = 2;
    private const int UpgradeCost = -1;
    private const int BaseAmount = 1;
    private const int BaseShadowPerBlock = 4;
    private const int UpgradeShadowPerBlock = -2;
    private const int BaseMaxBlock = 15;
    private const int UpgradeMaxBlock = 15;
    private const int MaxShadow = 60;

    protected DarkRift() : base(BaseCost, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    protected override LocString ShadowcastDescription => new("cards", $"{Id.Entry}.shadowcast");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<DarkRiftPower>(BaseAmount),
        new DynamicVar("ShadowPerBlock", BaseShadowPerBlock),
        new DynamicVar("MaxBlock", BaseMaxBlock),
        new DynamicVar("MaxShadow", MaxShadow)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            foreach (var tip in base.AdditionalHoverTips)
                yield return tip;

            var power = ModelDb.Power<DarkRiftPower>().ToMutable();
            power.DynamicVars["ShadowPerBlock"].BaseValue = DynamicVars["ShadowPerBlock"].BaseValue;
            power.DynamicVars["MaxBlock"].BaseValue = DynamicVars["MaxBlock"].BaseValue;
            var description = power.Description;
            DynamicVars.AddTo(description);
            description.Add("Amount", DynamicVars["DarkRiftPower"].IntValue);
            yield return new HoverTip(power, description.GetFormattedText(), isSmart: false);
            yield return HoverTipFactory.Static(StaticHoverTip.Block);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DarkRiftPower.Give(choiceContext, Owner.Creature, DynamicVars["DarkRiftPower"].IntValue,
            DynamicVars["ShadowPerBlock"].IntValue, DynamicVars["MaxBlock"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(UpgradeCost);
        DynamicVars["ShadowPerBlock"].UpgradeValueBy(UpgradeShadowPerBlock);
        DynamicVars["MaxBlock"].UpgradeValueBy(UpgradeMaxBlock);
    }
}
