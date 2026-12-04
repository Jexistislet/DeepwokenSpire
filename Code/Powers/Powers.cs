using STS2RitsuLib.Content;
using STS2RitsuLib.Scaffolding.Content;

namespace DeepwokenSpire.Code.Powers;

public abstract class Powers : ModPowerTemplate
{
    public override string CustomIconPath => $"res://DeepwokenSpire/images/powers/icons/{ImageName}.res";
    public override string CustomBigIconPath => $"res://DeepwokenSpire/images/powers/big/{ImageName}.res";

    protected virtual string ImageName => ModContentRegistry.NormalizePublicStem(GetType().Name).ToLowerInvariant();
}
