using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class CasterUpgradePower : CasterStancePower
{
    public override string? CustomIconPath => "res://Blaze/images/powers/stance_upgrade_power.png";
    public override string? CustomBigIconPath => CustomIconPath;
}
