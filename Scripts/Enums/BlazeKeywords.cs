using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Blaze.Scripts.Enums;

[RegisterOwnedCardKeyword(nameof(Candled), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
public static class BlazeKeywords
{
    public static readonly string Candled = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(Candled));
    public static readonly CardKeyword CandledKeyword = Candled.GetModCardKeyword();
}
