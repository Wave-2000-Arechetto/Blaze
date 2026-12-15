using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class PurifyPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private Dictionary<CardModel, bool> _modified = [];
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _modified = new Dictionary<CardModel, bool>(_modified);
    }
    private void EnableCurse(CardModel card)
    {
        if (card.Type != CardType.Curse || card.Owner?.Creature != Owner || _modified.ContainsKey(card)) return;
        var wasUnplayable = card.Keywords.Contains(CardKeyword.Unplayable);
        _modified[card] = wasUnplayable;
        if (wasUnplayable)
        {
            CardCmd.RemoveKeyword(card, CardKeyword.Unplayable);
            card.EnergyCost.SetThisCombat(0);
        }
    }
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (Owner.Player?.PlayerCombatState is { } state)
            foreach (var card in state.AllCards.ToList()) EnableCurse(card);
        return Task.CompletedTask;
    }
    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        EnableCurse(card);
        return Task.CompletedTask;
    }
    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Card.Type != CardType.Curse || play.Card.Owner?.Creature != Owner) return;
        await CreatureCmd.Damage(context, Owner, 1, ValueProp.Unblockable | ValueProp.Unpowered, Owner, play.Card, play);
        if (Owner.IsDead) return;
        await CardCmd.Exhaust(context, play.Card);
        await CardPileCmd.Draw(context, (int)Amount, Owner.Player!);
    }
    public override Task AfterRemoved(Creature oldOwner)
    {
        foreach (var (card, wasUnplayable) in _modified)
            if (wasUnplayable)
            {
                CardCmd.ApplyKeyword(card, CardKeyword.Unplayable);
                card.EnergyCost.SetThisCombat(card.EnergyCost.Canonical);
            }
        _modified.Clear();
        return Task.CompletedTask;
    }
}
