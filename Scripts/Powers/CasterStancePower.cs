using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class CasterStancePower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
        {
            if (Owner.Player != null) BlazeRunState.SetStance(Owner.Player, true);
            var enhanced = Owner.HasPower<StanceUpgradePower>();
            await PowerCmd.Apply<BlazeTemporaryStrengthPower>(choiceContext, Owner, enhanced ? 3 : 2, Owner, null);
            if (enhanced)
            {
                foreach (var enemy in CombatState.HittableEnemies.ToList())
                {
                    var results = await CreatureCmd.Damage(choiceContext, enemy, 5, ValueProp.Unpowered, Owner);
                    if (results.Any(r => r.UnblockedDamage > 0) && !enemy.IsDead)
                        await BlazeMechanics.ApplyBurnFromFireDamage(choiceContext, enemy, Owner);
                }
            }
        }
    }

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer == Owner && target.Side != Owner.Side && result.UnblockedDamage > 0 && props.IsPoweredAttack() && cardSource is not Blaze.Scripts.Cards.BlazeCard { DealsBurnDamage: true })
        {
            await BlazeMechanics.ApplyBurn(choiceContext, target, 1, Owner);
        }
    }

}

