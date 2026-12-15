using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class BlazeTemporaryStrengthPower : TemporaryStrengthPower, IModPowerAssetOverrides
{
    public override AbstractModel OriginModel => ModelDb.Power<CasterStancePower>();

    // Vanilla's temporary-power UI only supports card, potion and relic origins.
    // This power comes from a stance, so supply its UI without the vanilla casts.
    public override LocString Title => ModelDb.Power<CasterStancePower>().Title;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>()];

    public string CustomIconPath => ModelDb.Power<StrengthPower>().PackedIconPath;
    public string CustomBigIconPath => ModelDb.Power<StrengthPower>().ResolvedBigIconPath;
    public PowerAssetProfile AssetProfile => new(CustomIconPath, CustomBigIconPath);
}
