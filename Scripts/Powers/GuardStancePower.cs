using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public class GuardStancePower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override LocString Description => this is GuardUpgradePower ? new("powers", "BLAZE_POWER_GUARD_UPGRADE_POWER.description") : base.Description;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this)
        {
            return;
        }

        if (Owner.Player != null) BlazeRunState.SetStance(Owner.Player, false);
        var enhanced = this is GuardUpgradePower;
        await CreatureCmd.GainBlock(Owner, enhanced ? 12 : 8, ValueProp.Unpowered, null);
        if (enhanced && Owner.Player != null)
            await BlazeMechanics.BringCandledCards(choiceContext, Owner.Player, 1);
    }

    public override async Task<Task> AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner && props.IsPoweredAttack() && dealer != null && dealer.Side != Owner.Side)
        {
            await BlazeMechanics.ApplyBurn(choiceContext, dealer, 1, Owner);
        }

        return Task.CompletedTask;
    }
}

