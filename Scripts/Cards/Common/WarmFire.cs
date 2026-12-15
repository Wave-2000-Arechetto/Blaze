using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class WarmFire : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    public WarmFire() : base(2, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) => await BlazeMechanics.BringCandledCards(context, Owner, DynamicVars.Cards.IntValue);
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
