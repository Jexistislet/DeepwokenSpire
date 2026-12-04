using DeepwokenSpire.Code.Pools;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Scaffolding.Content;

namespace DeepwokenSpire.Code.Characters;

public abstract class Characters<TCardPool> : ModCharacterTemplate<TCardPool, RelicPools, PotionPools>
    where TCardPool : CardPoolModel
{
    public override string? CustomIconTexturePath =>
        IconRelic?.CustomIconPath ?? base.CustomIconTexturePath;
    public override string? CustomIconOutlineTexturePath =>
        IconRelic?.CustomIconOutlinePath ?? base.CustomIconOutlineTexturePath;

    protected abstract override IEnumerable<CardModel> LocalStartingDeck { get; }
    protected abstract override IEnumerable<RelicModel> LocalStartingRelics { get; }
    public override bool RequiresEpochAndTimeline => false;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 80;
    public override int StartingGold => 99;
    public override int MaxEnergy => 3;
    public override float AttackAnimDelay => 0.15f;
    public override float CastAnimDelay => 0.25f;

    public override List<string> GetArchitectAttackVfx() =>
    [
        "vfx/vfx_attack_slash",
        "vfx/vfx_attack_blunt"
    ];

    private ModRelicTemplate? IconRelic => LocalStartingRelics.FirstOrDefault() as ModRelicTemplate;
}
