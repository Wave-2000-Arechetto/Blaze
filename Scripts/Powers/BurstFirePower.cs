using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class BurstFirePower : BlazePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        // Application, rather than amount changes, marks entry into Burst.
        // This also covers future cards that apply Burst directly.
        foreach (var player in CombatState.Players)
        {
            if (player.Creature.Side != Owner.Side)
            {
                foreach (var relic in player.Relics.OfType<global::Blaze.Scripts.Relics.MeltPoint>())
                    await relic.HealOnTrigger();
            }
            var fireCloud = player.Creature.GetPower<FireCloudPower>();
            if (player.Creature.Side != Owner.Side && fireCloud != null)
                await MegaCrit.Sts2.Core.Commands.CardPileCmd.Draw(
                    new ThrowingPlayerChoiceContext(), (int)fireCloud.Amount, player);
        }
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return target == Owner && props.IsPoweredAttack() ? 1m : 0m;
    }

    public override async Task AfterSideTurnEnd(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Combat.CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
        {
            await MegaCrit.Sts2.Core.Commands.PowerCmd.Decrement(this);
        }
    }
}
