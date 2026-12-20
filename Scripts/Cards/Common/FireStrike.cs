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
using STS2RitsuLib.Keywords;
namespace Blaze.Scripts.Cards.Common;
[RegisterCard(typeof(BlazeCardPool))]
public sealed class FireStrike : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(BlazeKeywords.ChangeStanceKeyword),
        HoverTipFactory.FromPower<GuardStancePower>(),
        HoverTipFactory.FromPower<CasterStancePower>(),
    ];
    public override bool DealsBurnDamage => true;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    public FireStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5, ValueProp.Move), new DynamicVar("ExtraBurn", 2)];
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, p).Targeting(p.Target!).Execute(c);
        if (p.Target != null && !p.Target.IsDead && attack.Results.SelectMany(r => r).Any(r => r.UnblockedDamage > 0))
            await BlazeMechanics.ApplyBurnFromFireDamage(c, p.Target, Owner.Creature);
        if (Owner.Creature.GetPower<CasterStancePower>() != null && p.Target != null)
            await BlazeMechanics.ApplyBurn(c, p.Target, (int)DynamicVars["ExtraBurn"].BaseValue, Owner.Creature);
        if (Owner.Creature.GetPower<GuardStancePower>() != null)
            await BlazeMechanics.SwitchStance(c, Owner.Creature);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
