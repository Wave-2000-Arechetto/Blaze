using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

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
            // Each projectile has its own target roll and HP-damage check.
            // Unpowered prevents Strength and stance attacks from duplicating burn.
            var results = await CreatureCmd.Damage(context, target, 1, ValueProp.Unpowered, Owner);
            if (results.Any(r => r.UnblockedDamage > 0) && !target.IsDead)
                await BlazeMechanics.ApplyBurnFromFireDamage(context, target, Owner);
            await PowerCmd.Decrement(this);
        }
    }
}
