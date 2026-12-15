using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Fire_Start : BlazeCard
{
    public override bool DealsBurnDamage => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(2, ValueProp.Unpowered), new DynamicVar("Hits", 3)];

    public Fire_Start() : base(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        for (var i = 0; i < (int)DynamicVars["Hits"].BaseValue; i++)
        {
            var targets = CombatState.HittableEnemies.ToList();
            if (targets.Count == 0)
                break;

            var target = targets.TakeRandom(1, Owner.RunState.Rng.CombatCardSelection).First();
            var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(target).Execute(context);
            if (!target.IsDead && attack.Results.SelectMany(r => r).Any(r => r.UnblockedDamage > 0))
                await BlazeMechanics.ApplyBurnFromFireDamage(context, target, Owner.Creature);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
