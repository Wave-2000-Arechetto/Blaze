using Blaze.Scripts.Cards;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Curse;

[RegisterCard(typeof(CurseCardPool))]
public sealed class CurseImpulse : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];
    public CurseImpulse() : base(-1, CardType.Curse, CardRarity.Curse, TargetType.None) { }
    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (!PileType.Hand.GetPile(Owner).Cards.Contains(this)) return;
        var candidates = PileType.Hand.GetPile(Owner).Cards.Where(c => c != this).ToList();
        if (candidates.Count == 0) return;
        var chosen = candidates[Owner.RunState.Rng.CombatCardSelection.NextInt(candidates.Count)];
        await CardCmd.Discard(context, chosen);
        if (IsCandled)
            await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) => Task.CompletedTask;
    protected override void OnUpgrade() { }
}
