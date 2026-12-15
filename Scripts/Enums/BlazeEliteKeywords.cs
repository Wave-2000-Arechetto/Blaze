using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Blaze.Scripts.Enums;

[RegisterOwnedCardKeyword(nameof(EliteOperator), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
public static class BlazeEliteKeywords
{
    public static readonly string EliteOperator = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(EliteOperator));
    public static readonly CardKeyword EliteOperatorKeyword = EliteOperator.GetModCardKeyword();
}
