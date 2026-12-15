using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Tangyuan : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
    public Tangyuan() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override bool IsPlayable => base.IsPlayable && PileType.Draw.GetPile(Owner).Cards.Any(c => c.Type == CardType.Curse);
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await DrawRandomType(context, CardType.Curse, 1);
        await DrawRandomNonType(context, CardType.Curse, DynamicVars.Cards.IntValue);
    }
    private async Task DrawRandomType(PlayerChoiceContext context, CardType type, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var pile = PileType.Draw.GetPile(Owner).Cards;
            var candidates = pile.Where(c => c.Type == type).ToList();
            if (candidates.Count == 0) return;
            var chosen = candidates[Owner.RunState.Rng.CombatCardSelection.NextInt(candidates.Count)];
            await CardPileCmd.Add(chosen, PileType.Hand, CardPilePosition.Bottom);
        }
    }
    private async Task DrawRandomNonType(PlayerChoiceContext context, CardType type, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var pile = PileType.Draw.GetPile(Owner).Cards;
            var candidates = pile.Where(c => c.Type != type).ToList();
            if (candidates.Count == 0) return;
            var chosen = candidates[Owner.RunState.Rng.CombatCardSelection.NextInt(candidates.Count)];
            await CardPileCmd.Add(chosen, PileType.Hand, CardPilePosition.Bottom);
        }
    }
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
