using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class NextTurnChangePower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side)
            return;

        await BlazeMechanics.SwitchStance(new ThrowingPlayerChoiceContext(), Owner);
        await MegaCrit.Sts2.Core.Commands.PowerCmd.Remove(this);
    }
}
