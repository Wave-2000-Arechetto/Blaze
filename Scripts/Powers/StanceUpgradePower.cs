using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class StanceUpgradePower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        var context = new ThrowingPlayerChoiceContext();
        if (Owner.GetPower<GuardStancePower>() is { } guard)
        {
            await PowerCmd.Remove(guard);
            await PowerCmd.Apply<GuardStancePower>(context, Owner, 1, Owner, cardSource);
        }
        else if (Owner.GetPower<CasterStancePower>() is { } caster)
        {
            await PowerCmd.Remove(caster);
            await PowerCmd.Apply<CasterStancePower>(context, Owner, 1, Owner, cardSource);
        }
    }
}
