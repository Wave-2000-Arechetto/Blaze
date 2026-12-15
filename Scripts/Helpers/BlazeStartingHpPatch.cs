using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Entities.Ascension;
using System.Runtime.CompilerServices;

namespace Blaze.Scripts.Helpers;

// StartingHp initializes maximum HP as well. Only a freshly created player
// starts injured; loading a save must retain its saved current HP.
[HarmonyPatch(typeof(Player), nameof(Player.CreateForNewRun),
    new[] { typeof(CharacterModel), typeof(UnlockState), typeof(ulong) })]
public static class BlazeStartingHpPatch
{
    [HarmonyPostfix]
    public static void SetStartingHp(Player __result)
    {
        if (__result.Character is global::Blaze.Scripts.Characters.Blaze)
            __result.Creature.SetCurrentHpInternal(65);
    }
}

// Neow clears current HP and heals from zero. Scope the override to that exact
// initialization, so later healing and loading a finished event stay untouched.
[HarmonyPatch(typeof(AncientEventModel), "BeforeEventStarted", new[] { typeof(bool) })]
public static class BlazeNeowStartingHpPatch
{
    internal static readonly ConditionalWeakTable<MegaCrit.Sts2.Core.Entities.Creatures.Creature, object> Initializing = new();

    [HarmonyPrefix]
    public static void Begin(AncientEventModel __instance, bool isPreFinished)
    {
        if (!isPreFinished && __instance is MegaCrit.Sts2.Core.Models.Events.Neow
            && __instance.Owner.Character is global::Blaze.Scripts.Characters.Blaze)
            Initializing.GetValue(__instance.Owner.Creature, _ => new object());
    }

    [HarmonyPostfix]
    public static void End(AncientEventModel __instance, ref Task __result)
    {
        if (Initializing.TryGetValue(__instance.Owner.Creature, out _))
            __result = Finish(__result, __instance.Owner.Creature);
    }

    private static async Task Finish(Task task, MegaCrit.Sts2.Core.Entities.Creatures.Creature creature)
    {
        try { await task; }
        finally { Initializing.Remove(creature); }
    }
}

[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Commands.CreatureCmd), "Heal",
    new[] { typeof(MegaCrit.Sts2.Core.Entities.Creatures.Creature), typeof(decimal), typeof(bool) })]
public static class BlazeNeowHealAmountPatch
{
    [HarmonyPrefix]
    public static void SetAmount(MegaCrit.Sts2.Core.Entities.Creatures.Creature creature, ref decimal amount)
    {
        if (!BlazeNeowStartingHpPatch.Initializing.TryGetValue(creature, out _)) return;
        amount = creature.Player.RunState.AscensionLevel >= 6 ? 50 : 65;
    }
}
[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter),
    new[] { typeof(NCharacterSelectButton) })]
public static class BlazeStartingHpPreviewPatch
{
    [HarmonyPostfix]
    public static void ShowStartingHp(NCharacterSelectScreen __instance, NCharacterSelectButton charSelectButton)
    {
        if (charSelectButton.IsLocked || charSelectButton.IsRandom
            || charSelectButton.Character is not global::Blaze.Scripts.Characters.Blaze) return;
        __instance.GetNode("InfoPanel/VBoxContainer/HpGoldSpacer/HpGold/Hp/Label")
            .Set("text", "65/80");
    }
}
