using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class EnergySiphon : Shadowcast
{
    private const int BaseCost = 1;
    private const int BaseAmount = 1;
    private const int BaseWeakPerEnergy = 15;
    private const int UpgradeWeakPerEnergy = -5;
    private const int BaseEnergy = 1;

    protected EnergySiphon() : base(BaseCost, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<EnergySiphonPower>(BaseAmount),
        new DynamicVar("WeakPerEnergy", BaseWeakPerEnergy),
        new EnergyVar(BaseEnergy)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        PowerHoverTip,
        EnergyHoverTip
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await EnergySiphonPower.Give(choiceContext, Owner.Creature,
            DynamicVars["EnergySiphonPower"].IntValue, DynamicVars["WeakPerEnergy"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["WeakPerEnergy"].UpgradeValueBy(UpgradeWeakPerEnergy);
    }

    private IHoverTip PowerHoverTip
    {
        get
        {
            var power = ModelDb.Power<EnergySiphonPower>().ToMutable();
            power.DynamicVars["WeakPerEnergy"].BaseValue = DynamicVars["WeakPerEnergy"].BaseValue;
            var description = power.Description;
            description.Add("Amount", DynamicVars["EnergySiphonPower"].IntValue);
            return CreatePowerTip(description, power);
        }
    }
}
