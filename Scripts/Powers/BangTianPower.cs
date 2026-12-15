using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class BangTianPower : BlazePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side) return;
        var context = new ThrowingPlayerChoiceContext();
        await CreatureCmd.Damage(context, Owner, Amount, MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered, Owner);
        await PowerCmd.Apply<BangTianPower>(context, Owner, 5, Owner, null);
    }
}
