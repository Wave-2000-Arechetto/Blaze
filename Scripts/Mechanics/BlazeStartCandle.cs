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
    public static readonly SavedAttachedState<CardModel, bool> Marked =
        new("BlazeStartCandle", _ => false);

    // 只用于牌组原卡，不要用于战斗中的临时副本。
    public static void MarkCandled(CardModel card)
    {
        Marked[card] = true;
        card.AddModKeyword(BlazeKeywords.CandledKeyword);
    }

    public static async Task Choose(PlayerChoiceContext context, Player player)
    {
        var cards = player.Deck.Cards
            .Where(c => !Marked[c])
            .ToList();

        if (cards.Count == 0) return;

        var selected = await CardSelectCmd.FromSimpleGrid(
            context,
            cards,
            player,
            new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1)
            {
                Cancelable = true
            });

        foreach (var card in selected)
            MarkCandled(card);
    }

    public static async Task Apply(PlayerChoiceContext context, Player player)
    {
        var combatCards = player.PlayerCombatState?.AllCards.ToList();
        if (combatCards == null) return;

        // 读档后关键词不一定还在，根据持久化的 Marked 恢复牌组显示。
        foreach (var deckCard in player.Deck.Cards.Where(c => Marked[c]))
        {
            if (!deckCard.HasModKeyword(BlazeKeywords.CandledKeyword))
                deckCard.AddModKeyword(BlazeKeywords.CandledKeyword);
        }

        // 将所有已标记牌组原卡对应的战斗副本放入燃烛台。
        var cards = combatCards
            .Where(c => c.DeckVersion is { } deck && Marked[deck])
            .ToList();

        foreach (var card in cards)
        {
            // 清除从牌组原卡克隆继承的关键词，避免被 CandleChosenCard 误判为“已在战斗中燃烛”。
            card.RemoveModKeyword(BlazeKeywords.CandledKeyword);
            await BlazeMechanics.CandleChosenCard(context, player, card);
        }
    }
}