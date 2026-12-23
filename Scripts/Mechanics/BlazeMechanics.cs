using Blaze.Scripts.Powers;
using Blaze.Scripts.Enums;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Random;

namespace Blaze.Scripts.Mechanics;

public static class BlazeMechanics
{
    public const int BurnThreshold = 5;

    public static async Task ApplyBurn(PlayerChoiceContext context, Creature target, int amount, Creature source)
    {
        if (target.IsDead || target.Side == source.Side || amount <= 0)
        {
            return;
        }

        if (target.GetPower<BurstFirePower>() != null)
        {
            await CreatureCmd.Damage(context, target, amount * 2, MegaCrit.Sts2.Core.ValueProps.ValueProp.Unblockable | MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered, source);
            return;
        }

        await PowerCmd.Apply<BurnPower>(context, target, amount, source, null);
    }

    public static async Task ApplyBurnFromFireDamage(PlayerChoiceContext context, Creature target, Creature source)
    {
        await ApplyBurn(context, target, 1, source);
        if (target.HasPower<ElementEnhancePower>()) 
        {
            await ApplyBurn(context, target, 1, source);
        }
    }

    public static bool ShouldCandle(CardModel card) => !card.Keywords.Contains(BlazeKeywords.CandledKeyword) && !card.Keywords.Contains(BlazeKeywords.BringKeyword);

    public static async Task StoreCandleCard(PlayerChoiceContext context, Player player, CardModel card)
    {
        var state = BlazeRunState.For(player.Creature);
        var alreadyStored = state.Contains(card);
        state.Add(card);
        if (!alreadyStored && player.Creature.GetPower<RitualFirePower>() is { } ritual)
            await PowerCmd.Apply<StrengthPower>(context, player.Creature, ritual.Amount, player.Creature, card);
    }

    public static async Task CandleOneFromHand(PlayerChoiceContext context, Player player, CardModel source)
    {
        if (PileType.Hand.GetPile(player).IsEmpty)
        {
            return;
        }

        var selected = await CardSelectCmd.FromHandForDiscard(
            context,
            player,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1),
            c => ShouldCandle(c),
            source);
        var card = selected.FirstOrDefault();
        if (card == null)
        {
            return;
        }

        CardCmd.ApplyKeyword(card, BlazeKeywords.CandledKeyword);
        await CardCmd.Exhaust(context, card);
        await StoreCandleCard(context, player, card);
        CardCmd.Preview(card);
    }

    public static async Task CandleChosenCard(PlayerChoiceContext context, Player player, CardModel card)
    {
        if (!ShouldCandle(card))
        {
            return;
        }
        if (!card.Keywords.Contains(BlazeKeywords.CandleKeyword))
        {
            CardCmd.ApplyKeyword(card, BlazeKeywords.CandledKeyword);
        }
        await CardCmd.Exhaust(context, card);
        await StoreCandleCard(context, player, card);
    }
    public static async Task CandleChosenCard(PlayerChoiceContext context, Player player, CardModel card, bool preview)
    {
        if (!ShouldCandle(card))
        {
            return;
        }
        if (!card.Keywords.Contains(BlazeKeywords.CandleKeyword))
        {
            CardCmd.ApplyKeyword(card, BlazeKeywords.CandledKeyword);
        }
        await CardCmd.Exhaust(context, card);
        await StoreCandleCard(context, player, card);
        if (preview)
            CardCmd.Preview(card);
    }

    public static async Task ChooseAndCandleCard(PlayerChoiceContext context, Player player, IReadOnlyList<CardModel> cards, CardModel source)
    {
        if (cards.Count == 0)
            return;

        var selected = await CardSelectCmd.FromSimpleGrid(context, cards.Where(ShouldCandle).ToList(), player, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1));
        if (selected != null)
        {
            await CandleChosenCard(context, player, selected.FirstOrDefault()!, true);
            
        }
            

    }

    public static async Task CandleRandomHandCard(PlayerChoiceContext context, Player player, CardModel source)
    {
        if (!PileType.Hand.GetPile(player).Cards.Any(c => c != source))
            return;

        var selected = await CardSelectCmd.FromHand(context, player,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1), c => c != source && ShouldCandle(c), source);
        var card = selected.FirstOrDefault();
        if (card != null)
        {
            await CandleChosenCard(context, player, card, true);
        }
    }

    public static async Task CandleCardFromDrawPile(PlayerChoiceContext context, Player player, CardModel source)
    {
        var pile = PileType.Draw.GetPile(player);
        if (pile.IsEmpty)
            return;

        var selected = await CardSelectCmd.FromSimpleGrid(context, pile.Cards.Where(ShouldCandle).ToList(), player,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1));
        var card = selected.FirstOrDefault();
        if (card != null)
        {
            await CandleChosenCard(context, player, card, true);
            
        }
    }

    public static async Task BringAndDraw(PlayerChoiceContext context, Player player, int amount)
    {
        await BringCandledCards(context, player, 1);
        await CardPileCmd.Draw(context, amount, player);
    }

    public static async Task ExhaustHandAndBring(PlayerChoiceContext context, Player player, int extra)
    {
        var cards = PileType.Hand.GetPile(player).Cards.ToList();
        foreach (var card in cards)
            await CardCmd.Exhaust(context, card);

        await BringCandledCards(context, player, cards.Count + extra);
    }

    public static async Task DrawOneOfEachAvailableType(PlayerChoiceContext context, Player player)
    {
        foreach (var type in new[] { CardType.Attack, CardType.Skill, CardType.Power, CardType.Status, CardType.Curse })
        {
            var pile = PileType.Draw.GetPile(player);
            var candidates = pile.Cards.Where(c => c.Type == type).ToList();
            if (candidates.Count == 0)
                continue;

            var card = candidates[player.RunState.Rng.CombatCardSelection.NextInt(candidates.Count)];
            await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom);
        }
    }

    public static async Task ExhaustDrawnCursesAndStatuses(PlayerChoiceContext context, IEnumerable<CardModel> drawn)
    {
        foreach (var card in drawn.Where(c => c.Type is CardType.Curse or CardType.Status).ToList())
            await CardCmd.Exhaust(context, card);
    }

    public static async Task BringUntilCurse(PlayerChoiceContext context, Player player, int amount)
    {
        var state = BlazeRunState.For(player.Creature);
        var indices = Enumerable.Range(0, state.Cards.Count).ToList()
            .TakeRandom(Math.Min(amount, state.Cards.Count), player.RunState.Rng.CombatCardSelection)
            .ToList();
        var foundCurse = false;
        foreach (var index in indices)
        {
            var stored = state.GetAt(index);
            if (stored == null) continue;
            var copy = stored.CreateClone();
            if (copy == null) continue;
            CardCmd.ApplyKeyword(copy, BlazeKeywords.CandledKeyword);
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, player);
            copy.EnergyCost.AddThisCombat(-1);
            foundCurse |= stored.Type == CardType.Curse;
        }

        if (foundCurse && state.Cards.Count > 0)
            await BringUntilCurse(context, player, amount);
    }

    public static async Task CandleCurrentHand(PlayerChoiceContext context, Player player, CardModel source)
    {
        var cards = PileType.Hand.GetPile(player).Cards.Where(c => c != source).ToList();
        foreach (var card in cards.Where(c => ShouldCandle(c)))
        {
            if (ShouldCandle(card))
            {
                await CandleChosenCard(context, player, card, true);
            }
        }
    }

    public static async Task ExhaustAllHandAndBring(PlayerChoiceContext context, Player player, int amount)
    {
        var count = PileType.Hand.GetPile(player).Cards.Count;
        await ExhaustHandAndBring(context, player, amount);
        if (amount != count)
            await BringCandledCards(context, player, amount - count);
    }

    public static async Task BringCandledCards(PlayerChoiceContext context, Player player, int amount)
    {
        var state = BlazeRunState.For(player.Creature);
        if (state.Cards.Count == 0)
        {
            return;
        }

        var takeCount = Math.Min(amount, state.Cards.Count);
        var indices = Enumerable.Range(0, state.Cards.Count).ToList()
            .TakeRandom(takeCount, player.RunState.Rng.CombatCardSelection)
            .OrderByDescending(index => index)
            .ToList();

        foreach (var index in indices)
        {
            var storedCard = state.GetAt(index);
            if (storedCard == null)
            {
                continue;
            }

            // 秉烛生成副本；燃烛台记录继续存在，直到被燃尽。
            var card = storedCard.CreateClone();
            if (card == null)
            {
                continue;
            }

            CardCmd.ApplyKeyword(card, BlazeKeywords.CandledKeyword);

            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
            card.EnergyCost.AddThisCombat(-1);
        }
    }

    public static async Task ChooseAndBurnOut(PlayerChoiceContext context, Player player, int amount)
    {
        var state = BlazeRunState.For(player.Creature);
        var candidates = state.Cards.ToList();
        var count = Math.Min(amount, candidates.Count);
        if (count <= 0) return;
        var selected = candidates.Count <= count ? candidates :
            (await CardSelectCmd.FromSimpleGrid(context, candidates, player,
                new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, count))).ToList();
        foreach (var stored in selected)
        {
            var index = state.Cards.ToList().IndexOf(stored);
            if (index >= 0) await BurnOutCandledCard(context, player, index);
        }
    }

    public static async Task BurnOutCandledCard(PlayerChoiceContext context, Player player, int index)
    {
        var state = BlazeRunState.For(player.Creature);
        var card = state.GetAt(index);
        if (card == null)
        {
            return;
        }

        var copy = card.CreateClone();
        CardCmd.ApplyKeyword(copy, BlazeKeywords.CandledKeyword);
        CardCmd.ApplyKeyword(copy, CardKeyword.Exhaust);
        copy.EnergyCost.AddThisCombat(-1);
        state.RemoveAt(index);
        await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, player);
    }

    public static async Task BurnOutCandledStrikesAndDefends(PlayerChoiceContext context, Player player)
    {
        var state = BlazeRunState.For(player.Creature);
        var matching = Enumerable.Range(0, state.Cards.Count)
            .Where(i => state.GetAt(i) is { } card &&
                        (card.Tags.Contains(CardTag.Strike) || card.Tags.Contains(CardTag.Defend)))
            .ToList();

        foreach (var index in matching.OrderByDescending(i => i))
        {
            var stored = state.RemoveAt(index);
            if (stored == null)
                continue;

            var copy = stored.CreateClone();
            if (copy == null)
                continue;

            CardCmd.ApplyKeyword(copy, BlazeKeywords.CandledKeyword);
            CardCmd.ApplyKeyword(copy, CardKeyword.Exhaust);
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, player);
            if (copy.EnergyCost.Canonical > 0)
                copy.EnergyCost.AddThisCombat(-1);
        }
    }

    public static async Task TriggerBurnout(PlayerChoiceContext context, BurnPower burn)
    {
        var target = burn.Owner;
        var stacks = burn.Amount;
        if (stacks < BurnThreshold)
        {
            return;
        }

        await PowerCmd.Remove(burn);
        await CreatureCmd.Damage(context, target, 10, MegaCrit.Sts2.Core.ValueProps.ValueProp.Unblockable | MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered, target);
        if (!target.IsDead)
        {
            await PowerCmd.Apply<BurstFirePower>(context, target, 2, burn.Owner, null);
        }
    }

    public static async Task SwitchStance(PlayerChoiceContext context, Creature owner)
    {
        var guardStance = owner.GetPower<GuardUpgradePower>() as GuardStancePower
            ?? owner.GetPower<GuardStancePower>();
        var casterStance = owner.GetPower<CasterUpgradePower>() as CasterStancePower
            ?? owner.GetPower<CasterStancePower>();
        var player = owner.Player;
        var targetCaster = guardStance != null || casterStance == null;
        var upgraded = owner.HasPower<StanceUpgradePower>();

        if (player != null)
            BlazeRunState.SetStance(player, targetCaster);

        if (targetCaster)
        {
            if (casterStance == null)
            {
                if (upgraded)
                    await PowerCmd.Apply<CasterUpgradePower>(context, owner, 1, owner, null);
                else
                    await PowerCmd.Apply<CasterStancePower>(context, owner, 1, owner, null);
            }
            if (guardStance != null)
                await PowerCmd.Remove(guardStance);
        }
        else
        {
            if (guardStance == null)
            {
                if (upgraded)
                    await PowerCmd.Apply<GuardUpgradePower>(context, owner, 1, owner, null);
                else
                    await PowerCmd.Apply<GuardStancePower>(context, owner, 1, owner, null);
            }
            if (casterStance != null)
                await PowerCmd.Remove(casterStance);
        }

        BlazeRunState.CaptureStance(owner);
    }
}