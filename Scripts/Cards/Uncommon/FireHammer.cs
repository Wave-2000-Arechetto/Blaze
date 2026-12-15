using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class FireHammer : BlazeCard
{
    public override bool DealsBurnDamage => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), new DynamicVar("Burn", 2)];

    public FireHammer() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).Execute(context);
        if (play.Target != null && !play.Target.IsDead && attack.Results.SelectMany(r => r).Any(r => r.UnblockedDamage > 0))
            await BlazeMechanics.ApplyBurnFromFireDamage(context, play.Target, Owner.Creature);
        if (IsCandled && play.Target != null)
            await BlazeMechanics.ApplyBurn(context, play.Target, (int)DynamicVars["Burn"].BaseValue, Owner.Creature);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
