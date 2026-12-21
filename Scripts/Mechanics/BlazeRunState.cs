using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using Blaze.Scripts.Powers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;

namespace Blaze.Scripts.Mechanics;

public static class BlazeRunState
{
    private static readonly ConditionalWeakTable<Creature, CandleState> CandleStates = new();
    private static readonly ConditionalWeakTable<Player, StanceState> StanceStates = new();

    public static CandleState For(Creature owner) => CandleStates.GetValue(owner, _ => new CandleState());

    public static Player? CurrentSfxStancePlayer { get; set; }

    public static class BlazeStartingHpPatch
{
    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.TriggerAnim))]
    [HarmonyPrefix]
    public static void SetSfxPlayer(Creature creature, string triggerName, float waitTime)
    {
        CurrentSfxStancePlayer = triggerName is "Attack" ? creature.Player : null;
    }
}
    public static bool IsCaster(Player? player)
    {
        if (player is null) return false;
        return StanceStates.GetValue(player, _ => new StanceState()).IsCaster;
    }

    public static void SetStance(Player player, bool isCaster) =>
        StanceStates.GetValue(player, _ => new StanceState()).IsCaster = isCaster;

    public static void CaptureStance(Creature creature)
    {
        var player = creature.Player;
        if (player?.Character is not Characters.Blaze) return;

        if (creature.GetPower<CasterUpgradePower>() != null || creature.GetPower<CasterStancePower>() != null)
            SetStance(player, true);
        else if (creature.GetPower<GuardUpgradePower>() != null || creature.GetPower<GuardStancePower>() != null)
            SetStance(player, false);
    }

    private sealed class StanceState
    {
        public bool IsCaster { get; set; }
    }
}

