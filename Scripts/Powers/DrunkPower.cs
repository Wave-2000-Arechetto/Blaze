using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class DrunkPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner) return;
        await PlayerCmd.GainEnergy((int)Amount, player);
        await CardPileCmd.Draw(context, (int)Amount, player);
        var count = Math.Min((int)Amount, PileType.Hand.GetPile(player).Cards.Count);
        if (count == 0) return;
        var selected = await CardSelectCmd.FromHand(context, player,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, count), null, null);
        foreach (var card in selected.ToList()) await BlazeMechanics.CandleChosenCard(context, player, card, true);
    }
}
