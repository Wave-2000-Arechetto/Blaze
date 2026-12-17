using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class FireCloud : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FireCloudPower>(2)];
    public FireCloud() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await PowerCmd.Apply<FireCloudPower>(context, Owner.Creature, DynamicVars["FireCloudPower"].IntValue, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
