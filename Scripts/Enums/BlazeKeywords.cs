using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Blaze.Scripts.Enums;

[RegisterOwnedCardKeyword(nameof(Candled), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
[RegisterOwnedCardKeyword(nameof(ChangeStance))]
public class BlazeKeywords
{
    public static readonly string Candled = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(Candled));

    public static readonly string ChangeStance = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(ChangeStance));
    public static readonly CardKeyword CandledKeyword = Candled.GetModCardKeyword();

    public static readonly CardKeyword ChangeStanceKeyword = ChangeStance.GetModCardKeyword();
}
