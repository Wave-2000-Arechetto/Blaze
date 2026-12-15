using System.Runtime.CompilerServices;
using Blaze.Scripts.Enums;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Utils;
using STS2RitsuLib.Keywords;

namespace Blaze.Scripts.Mechanics;

public static class BlazeStartCandle
{
    public static readonly SavedAttachedState<CardModel, bool> Marked = new("BlazeStartCandle", _ => false);

    public static async Task Choose(PlayerChoiceContext context, Player player)
    {
        var cards = player.Deck.Cards.Where(c => !Marked[c]).ToList();
        if (cards.Count == 0) return;
        var selected = await CardSelectCmd.FromSimpleGrid(context, cards, player,
            new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1) { Cancelable = true });
        foreach (var card in selected) Marked[card] = true;
    }

    public static async Task Apply(PlayerChoiceContext context, Player player)
    {
        var combatCards = player.PlayerCombatState?.AllCards.ToList();
        if (combatCards == null) return;

        // Blaze starts each encounter with one Strike and one Defend already candled.
        foreach (var tag in new[] { CardTag.Strike, CardTag.Defend })
        {
            // The automatic encounter candle is separate from cards selected by GoldInHeart.
            var starter = combatCards.FirstOrDefault(c => c.Tags.Contains(tag)
                && (c.DeckVersion is not { } deck || !Marked[deck]));
            if (starter != null)
                await BlazeMechanics.CandleChosenCard(context, player, starter);
        }

        var cards = combatCards.Where(c => c.DeckVersion is { } deck && Marked[deck]).ToList();
        foreach (var card in cards)
            await BlazeMechanics.CandleChosenCard(context, player, card);
    }
}
