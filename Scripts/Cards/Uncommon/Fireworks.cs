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
public sealed class Fireworks : BlazeCard
{
    public override bool DealsBurnDamage => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Unpowered)];
    public Fireworks() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        foreach (var enemy in CombatState.HittableEnemies.ToList())
        {
            enemy.Block = 0;
            var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, p).Targeting(enemy).Execute(c);
            if (!enemy.IsDead && attack.Results.SelectMany(r => r).Any(r => r.UnblockedDamage > 0))
                await BlazeMechanics.ApplyBurnFromFireDamage(c, enemy, Owner.Creature);
        }
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
