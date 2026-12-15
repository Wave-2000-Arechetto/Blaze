using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class WalkTogether : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];
    public WalkTogether() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null)
            return;

        var curseCount = PileType.Hand.GetPile(Owner).Cards.Count(c => c.Type == CardType.Curse)
            + PileType.Draw.GetPile(Owner).Cards.Count(c => c.Type == CardType.Curse)
            + PileType.Discard.GetPile(Owner).Cards.Count(c => c.Type == CardType.Curse)
            + BlazeRunState.For(Owner.Creature).Cards.Count(c => c.Type == CardType.Curse);
        if (IsUpgraded)
            curseCount += PileType.Exhaust.GetPile(Owner).Cards.Count(c => c.Type == CardType.Curse);

        for (var i = 0; i <= curseCount; i++)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).Execute(context);
    }

    protected override void OnUpgrade() { }
}
