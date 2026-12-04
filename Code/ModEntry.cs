using System.Reflection;
using DeepwokenSpire.Code.Patchs;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib.Interop;

namespace DeepwokenSpire;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "DeepwokenSpire";

    public static void Initialize()
    {
        CardKeywordsPatch.Register();
        new Harmony(ModId).PatchAll(Assembly.GetExecutingAssembly());
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, Assembly.GetExecutingAssembly());
    }
}
