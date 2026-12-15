using Blaze.Scripts.Enums;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Blaze.Scripts.Cards.Colorless;

public abstract class BlazeEliteCard : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [BlazeEliteKeywords.EliteOperatorKeyword];
    protected BlazeEliteCard(int energyCost, CardType type, CardRarity rarity, TargetType targetType)
        : base(energyCost, type, rarity, targetType) { }
}
