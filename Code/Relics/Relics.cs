using STS2RitsuLib.Content;
using STS2RitsuLib.Scaffolding.Content;

namespace DeepwokenSpire.Code.Relics;

public abstract class Relics : ModRelicTemplate
{
    public override string CustomIconPath => $"res://DeepwokenSpire/images/relics/icons/{ImageName}.res";
    public override string CustomBigIconPath => $"res://DeepwokenSpire/images/relics/big/{ImageName}.res";
    public override string CustomIconOutlinePath => $"res://DeepwokenSpire/images/relics/outlines/{ImageName}.res";

    protected virtual string ImageName => ModContentRegistry.NormalizePublicStem(GetType().Name).ToLowerInvariant();
}
