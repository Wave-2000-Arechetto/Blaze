using Blaze.Scripts.Data;
using STS2RitsuLib.Data;
using STS2RitsuLib.Utils.Persistence;
using System.Reflection;
using HarmonyLib;
using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Powers;
using Blaze.Scripts.Relics;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts;

[ModInitializer("Init")]
public static class Entry
{
    private static Harmony? _harmony;
    public static void Init()
    {
        var assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly);
        ModTypeDiscoveryHub.RegisterModAssembly("BLAZE", assembly);
        new Harmony("sts2.blaze").PatchAll(assembly);
        RitsuLibFramework.CreateContentPack("Blaze")
            .Apply();
        using (RitsuLibFramework.BeginModDataRegistration("Blaze"))
        {
            RitsuLibFramework.GetDataStore("Blaze").Register<SkinData>(
                key: "skin_data", fileName: "blaze_skin_data.json", scope: SaveScope.Global,
                defaultFactory: () => new SkinData(), autoCreateIfMissing: true);
        }
        _harmony = new Harmony("sts2.wave.Blaze");
		_harmony.PatchAll();
        Log.Debug("Blaze mod initialized.");
    }
}
