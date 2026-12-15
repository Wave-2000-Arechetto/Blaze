using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Basic;

[RegisterCard(typeof(TokenCardPool))]
public sealed class PlusTrain : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public PlusTrain() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) => await BlazeMechanics.SwitchStance(context, Owner.Creature);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
