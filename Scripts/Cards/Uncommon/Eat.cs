using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Eat : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => IsUpgraded ? [CardKeyword.Exhaust, CardKeyword.Retain] : [CardKeyword.Exhaust];
    public Eat() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) => BlazeMechanics.DrawOneOfEachAvailableType(context, Owner);
    protected override void OnUpgrade() { }
}
