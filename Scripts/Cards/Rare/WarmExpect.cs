using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class WarmExpect : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Amount", 2)];
    private bool _returnToHand;
    public WarmExpect() : base(0, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        _returnToHand = false;
        if (play.Target is not { } target) return;
        var wasBursting = target.HasPower<BurstFirePower>();
        await BlazeMechanics.ApplyBurn(context, target, (int)DynamicVars["Amount"].BaseValue, Owner.Creature);
        _returnToHand = !wasBursting && target.HasPower<BurstFirePower>();
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay play)
    {
        await base.AfterCardPlayedLate(context, play);
        if (play.Card != this) return;
        if (Pile?.Type == PileType.Exhaust) _returnToHand = false;
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card != this || !_returnToHand || Pile?.Type != PileType.Discard) return;
        _returnToHand = false;
        await CardPileCmd.Add(this, PileType.Hand);
    }

    protected override void OnUpgrade() => DynamicVars["Amount"].UpgradeValueBy(1);
}
