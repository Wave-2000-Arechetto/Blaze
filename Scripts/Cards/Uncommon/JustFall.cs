using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
namespace Blaze.Scripts.Cards.Uncommon;
[RegisterCard(typeof(BlazeCardPool))]
public sealed class JustFall : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12, ValueProp.Unpowered), new DynamicVar("Loss",3)];
    public JustFall() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CreatureCmd.Damage(c, Owner.Creature, DynamicVars["Loss"].BaseValue, ValueProp.Unblockable | ValueProp.Unpowered, Owner.Creature, this, p);
        await CreatureCmd.Damage(c, CombatState.HittableEnemies, DynamicVars.Damage.BaseValue, ValueProp.Move, Owner.Creature);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
