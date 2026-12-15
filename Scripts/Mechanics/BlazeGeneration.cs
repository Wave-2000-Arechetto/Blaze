using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Blaze.Scripts.Mechanics;

public static class BlazeGeneration
{
    public static async Task ChooseCandle(PlayerChoiceContext context, Player player, int minimumCost)
    {
        var combat = player.Creature.CombatState!;
        var options = ModelDb.CardPool<BlazeCardPool>().AllCards
            .Where(c => IsDiscoverable(c) && c.EnergyCost.Canonical >= minimumCost)
            .ToList().TakeRandom(3, player.RunState.Rng.CombatCardSelection)
            .Select(c => combat.CreateCard(c, player)).ToList();
        if (options.Count == 0) return;
        var selected = await CardSelectCmd.FromChooseACardScreen(context, options, player, canSkip: false);
        if (selected != null) await BlazeMechanics.StoreCandleCard(context, player, selected);
    }

    public static bool IsDiscoverable(CardModel card) => card.CanBeGeneratedInCombat &&
        card is not Cards.Common.WarmFire and not Cards.Uncommon.LongPaint and not Cards.Rare.DifferentRoad and not Cards.Rare.Noodle &&
        card.Rarity is CardRarity.Basic or CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare;

    public static async Task CandleOperator(PlayerChoiceContext context, Player player)
    {
        CardModel[] cards =
        [
            ModelDb.Card<Cards.Colorless.Ace>(),
            ModelDb.Card<Cards.Colorless.Logos>(),
            ModelDb.Card<Cards.Colorless.Mantra>(),
            ModelDb.Card<Cards.Colorless.Raidian>(),
            ModelDb.Card<Cards.Colorless.Rosmontis>(),
            ModelDb.Card<Cards.Colorless.Sharp>(),
            ModelDb.Card<Cards.Colorless.Stormeye>(),
            ModelDb.Card<Cards.Colorless.Touch>()
        ];
        var card = cards[player.RunState.Rng.CombatCardSelection.NextInt(cards.Length)];
        await BlazeMechanics.StoreCandleCard(context, player, player.Creature.CombatState!.CreateCard(card, player));
    }

    public static async Task Scry(PlayerChoiceContext context, Player player, int amount)
    {
        var cards = PileType.Draw.GetPile(player).Cards.Take(amount).ToList();
        if (cards.Count == 0) return;
        var selected = await CardSelectCmd.FromSimpleGrid(context, cards, player,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 0, cards.Count));
        foreach (var card in selected) await CardCmd.Discard(context, card);
    }
}
