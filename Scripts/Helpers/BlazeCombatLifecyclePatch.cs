using Blaze.Scripts.Mechanics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using Blaze.Scripts.Powers;

namespace Blaze.Scripts.Helpers;

/// <summary>
/// Combat-scoped Blaze state belongs to the character, not to the starter relic.
/// This runs before the engine dispatches any combat-start relic hooks, so removing
/// MeltPoint cannot leave cards candled in a later encounter.
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
public static class BlazeCombatLifecyclePatch
{
    [HarmonyPrefix]
    public static void ClearCandleStates(IRunState runState, ICombatState? combatState)
    {
        if (combatState == null)
            return;

        foreach (var player in combatState.Players)
            BlazeRunState.For(player.Creature).Clear();
    }

    [HarmonyPostfix]
    public static void RestoreStartCandles(ICombatState? combatState, ref Task __result)
    {
        if (combatState != null) __result = RestoreAfterStart(__result, combatState);
    }

    private static async Task RestoreAfterStart(Task original, ICombatState combatState)
    {
        await original;
        foreach (var player in combatState.Players)
        {
            if (player.Character is not global::Blaze.Scripts.Characters.Blaze) continue;
            var context = new ThrowingPlayerChoiceContext();
            var caster = BlazeRunState.IsCaster(player);
            if (caster)
            {
                await PowerCmd.Remove<GuardStancePower>(player.Creature);
                if (!player.Creature.HasPower<CasterStancePower>())
                    await PowerCmd.Apply<CasterStancePower>(context, player.Creature, 1, player.Creature, null);
            }
            else
            {
                await PowerCmd.Remove<CasterStancePower>(player.Creature);
                if (!player.Creature.HasPower<GuardStancePower>())
                    await PowerCmd.Apply<GuardStancePower>(context, player.Creature, 1, player.Creature, null);
            }
            await BlazeStartCandle.Apply(new ThrowingPlayerChoiceContext(), player);
        }
    }
}

// Capture before combat-end hooks and player cleanup remove temporary powers.
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatEnd))]
public static class BlazeCombatEndStancePatch
{
    [HarmonyPrefix]
    public static void Capture(ICombatState? combatState)
    {
        if (combatState == null) return;
        foreach (var player in combatState.Players)
            BlazeRunState.CaptureStance(player.Creature);
    }
}
