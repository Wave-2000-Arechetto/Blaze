using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class GetAllWeaponPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (!Owner.HasPower<CasterStancePower>() && dealer == Owner && target.Side != Owner.Side &&
            result.UnblockedDamage > 0 && props.IsPoweredAttack() && cardSource is not Blaze.Scripts.Cards.BlazeCard { DealsBurnDamage: true })
            await BlazeMechanics.ApplyBurn(context, target, 1, Owner);
    }

    public override async Task<Task> AfterDamageReceived(PlayerChoiceContext context, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (!Owner.HasPower<GuardStancePower>() && target == Owner && props.IsPoweredAttack() &&
            dealer != null && dealer.Side != Owner.Side)
            await BlazeMechanics.ApplyBurn(context, dealer, 1, Owner);
        return Task.CompletedTask;
    }

    // Preserve the missing stance's defensive effect through the enemy turn,
    // matching the original removal at the next player turn start.
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Side) await PowerCmd.Remove(this);
    }
}
