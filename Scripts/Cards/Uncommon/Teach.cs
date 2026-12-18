using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Teach : BlazeCard
{

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(BlazeKeywords.CandleKeyword),
        
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public Teach() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var options = ModelDb.CardPool<BlazeCardPool>().AllCards
            .Where(BlazeGeneration.IsDiscoverable)
            .ToList().TakeRandom(3, Owner.RunState.Rng.CombatCardSelection)
            .Select(c => CombatState.CreateCard(c, Owner)).ToList();
        if (options.Count == 0) return;
        var selected = await CardSelectCmd.FromChooseACardScreen(context, options, Owner, canSkip: false);
        if (selected == null) return;
        var stored = selected.CreateClone();
        await CardPileCmd.AddGeneratedCardToCombat(selected, PileType.Hand, Owner);
        // The stored copy is generated directly into the Candle, never removed
        // from the newly obtained hand card or charged an additional HP cost.
        await BlazeMechanics.StoreCandleCard(context, Owner, stored);
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
