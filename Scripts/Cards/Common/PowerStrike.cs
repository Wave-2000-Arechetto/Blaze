using Blaze.Scripts.Cards;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
namespace Blaze.Scripts.Cards.Common;
[RegisterCard(typeof(BlazeCardPool))]
public sealed class PowerStrike : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(BlazeKeywords.ChangeStanceKeyword),
        HoverTipFactory.FromPower<GuardStancePower>(),
        HoverTipFactory.FromPower<CasterStancePower>(),
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];
    public override TargetType TargetType => IsMutable && Owner?.Creature.GetPower<GuardStancePower>() != null
        ? TargetType.AllEnemies
        : TargetType.AnyEnemy;

    public PowerStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        if (Owner.Creature.GetPower<GuardStancePower>() != null)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, p).TargetingAllOpponents(CombatState).Execute(c);
        }
        else
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, p).Targeting(p.Target).Execute(c);
        }

        if (Owner.Creature.GetPower<CasterStancePower>() != null)
            await BlazeMechanics.SwitchStance(c, Owner.Creature);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
