using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
namespace Blaze.Scripts.Cards.Common;
[RegisterCard(typeof(BlazeCardPool))]
public sealed class ImpulseStrike : BlazeCard
{
    protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> AdditionalHoverTips =>
    [
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<Curse.CurseImpulse>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14, ValueProp.Move)];
    public ImpulseStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this,p).Targeting(p.Target).Execute(c);
        CardModel impulse = base.CombatState.CreateCard<Curse.CurseImpulse>(Owner);
        await CardPileCmd.Add(impulse, PileType.Discard, CardPilePosition.Bottom);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
