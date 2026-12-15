using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.UI;

[HarmonyPatch(typeof(NCombatUi), "Activate")]
public static class BlazeCandlePilePatch
{
    [HarmonyPostfix]
    private static void Postfix(NCombatUi __instance, CombatState state)
    {
        var player = MegaCrit.Sts2.Core.Context.LocalContext.GetMe(state);
        if (player.Character is not Characters.Blaze) return;
        var energyContainer = __instance.EnergyCounterContainer;
        if (energyContainer.GetNodeOrNull<BlazeCandlePileButton>("BlazeCandlePileButton") is not null) return;
        var button = new BlazeCandlePileButton
        {
            Name = "BlazeCandlePileButton",
            Position = new Vector2(5, -64),
            Size = new Vector2(190, 48)
        };
        energyContainer.AddChild(button);
        button.Bind(player);
    }
}
