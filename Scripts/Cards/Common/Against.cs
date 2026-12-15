using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using Blaze.Scripts.Mechanics;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Against : BlazeCard
{
    public override bool DealsBurnDamage => true;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];
    public Against() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var enemies = CombatState.HittableEnemies.ToList();
        var repeats = enemies.Count > 0 && enemies.All(e => e.Monster?.IntendsToAttack == true) ? 2 : 1;
        for (var i = 0; i < repeats; i++)
            foreach (var enemy in CombatState.HittableEnemies.ToList())
            {
                var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(enemy).Execute(context);
                if (attack.Results.SelectMany(r => r).Any(r => r.UnblockedDamage > 0) && !enemy.IsDead)
                    await BlazeMechanics.ApplyBurnFromFireDamage(context, enemy, Owner.Creature);
            }
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
