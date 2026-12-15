using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class BurnAgainPower : BlazePower
{
    private bool _used;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldDieLate(Creature creature) => creature != Owner || _used;
    public override async Task AfterPreventingDeath(Creature creature)
    {
        if (creature != Owner || _used) return;
        _used = true;
        await CreatureCmd.Heal(Owner, 10);
        await CreatureCmd.GainBlock(Owner, 30, ValueProp.Unpowered, null);
        await PowerCmd.Remove(this);
    }
}
