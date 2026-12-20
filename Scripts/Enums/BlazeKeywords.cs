using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Blaze.Scripts.Enums;

[RegisterOwnedCardKeyword(nameof(Candled), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
[RegisterOwnedCardKeyword(nameof(Candle))]
[RegisterOwnedCardKeyword(nameof(Bring))]
[RegisterOwnedCardKeyword(nameof(BringOut))]
[RegisterOwnedCardKeyword(nameof(ChangeStance))]
public class BlazeKeywords
{
    public static readonly string Candled = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(Candled));

    public static readonly string Candle = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(Candle));

    public static readonly string Bring = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(Bring));
    
    public static readonly string ChangeStance = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(ChangeStance));
    public static readonly string FireDamage = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(FireDamage));

    public static readonly string BringOut = ModContentRegistry.GetQualifiedKeywordId("Blaze", nameof(BringOut));
    
    public static readonly CardKeyword BringKeyword = Bring.GetModCardKeyword();
    public static readonly CardKeyword BringOutKeyword = BringOut.GetModCardKeyword();
    public static readonly CardKeyword CandledKeyword = Candled.GetModCardKeyword();
    public static readonly CardKeyword CandleKeyword = Candle.GetModCardKeyword();
    public static readonly CardKeyword FireDamageKeyword = FireDamage.GetModCardKeyword();
    public static readonly CardKeyword ChangeStanceKeyword = ChangeStance.GetModCardKeyword();
}
