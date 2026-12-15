using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace Blaze.Scripts.Powers;

public abstract class BlazePower : ModPowerTemplate
{
    public override string? CustomIconPath => $"res://Blaze/images/powers/{Id.Entry.ToLowerInvariant().Replace("blaze_power_", "")}.png";
    public override string? CustomBigIconPath => CustomIconPath;
}
