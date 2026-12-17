using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using BlazeOriginalVisuals.Integration;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class AmmunitionPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Card.Owner?.Creature != Owner || play.Card.Type != CardType.Attack) return;
        var shots = Math.Min(5, Amount);
        for (var i = 0; i < shots; i++)
        {
            var targets = CombatState.HittableEnemies.ToList();
            if (targets.Count == 0) break;
            var target = targets[Owner.Player!.RunState.Rng.CombatCardSelection.NextInt(targets.Count)];
            BlazeFx.PlayOn(target, "blaze2_skill_03_hit_02", 2, false);
            await Cmd.Wait(0.2f);
            var results = await CreatureCmd.Damage(context, target, 1, ValueProp.Unpowered, Owner);
            
            if (results.Any(r => r.UnblockedDamage > 0) && !target.IsDead)
                await BlazeMechanics.ApplyBurnFromFireDamage(context, target, Owner);
            await PowerCmd.Decrement(this);
        }
    }

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        Owner.GetCreatureNode()?.SetAnimationTrigger("Skill_3_Loop");
        
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        Owner.GetCreatureNode()?.SetAnimationTrigger("Idle");
    }


}
