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
using STS2RitsuLib.Combat.Rewards;
using MegaCrit.Sts2.Core.Rewards;
using MyMod.Scripts.Rewards;

namespace Blaze.Scripts;

[ModInitializer("Init")]
public static class Entry
{
    private static Harmony? _harmony;

    public static RewardType CandleRewardType { get; private set; }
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
            RitsuLibFramework.GetDataStore("Blaze").Register(
                key: "skin_data", fileName: "blaze_skin_data.json", scope: SaveScope.Global,
                defaultFactory: () => new SkinData(), autoCreateIfMissing: true);
        }

        CandleRewardType = ModRewardRegistry.For("Blaze")
            .RegisterOwned(
                // 奖励ID，最终生成 MYMOD_REWARD_TOKEN
                "candle",
                // 工厂函数，读档时保存的奖励重建为运行时对象
                (save, player, json) => new CandleACardReward(player))
            .RewardType;
        _harmony = new Harmony("sts2.wave.Blaze");
		_harmony.PatchAll();
        Log.Debug("Blaze mod initialized.");
    }
}
