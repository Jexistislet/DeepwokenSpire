using DeepwokenSpire.Code.Cards.CharacterCards.ContractorCards.AttunementCards.ShadowcastCards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;

namespace DeepwokenSpire.Code.Powers.ShadowcastPowers;

[RegisterPower]
public sealed class UmbralSlashPower : TemporaryStrengthPower, IModPowerAssetOverrides
{
    public PowerAssetProfile AssetProfile => PowerAssetProfile.Empty;
    public string CustomIconPath => "res://DeepwokenSpire/images/powers/icons/umbral_slash_power.res";
    public string CustomBigIconPath => "res://DeepwokenSpire/images/powers/big/umbral_slash_power.res";

    public override AbstractModel OriginModel => ModelDb.Card<ContractorUmbralSlash>();
}
