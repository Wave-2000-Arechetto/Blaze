using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Belief : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];
    public Belief() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play);
        if (PileType.Hand.GetPile(Owner).Cards.Any(c => c.Type == CardType.Curse)) await Hit(context, play);
    }
    private async Task Hit(PlayerChoiceContext context, CardPlay play) => await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).Execute(context);
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}
