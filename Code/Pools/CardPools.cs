using STS2RitsuLib.Scaffolding.Content;

namespace DeepwokenSpire.Code.Pools;

public abstract class CardPools : TypeListCardPoolModel
{
    public override string BigEnergyIconPath => "res://DeepwokenSpire/images/characters/big_energy.res";
    public override string TextEnergyIconPath => "res://DeepwokenSpire/images/characters/text_energy.res";

    public override bool IsColorless => false;
    public override string EnergyColorName => "deepwokenspire";
}
