using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class CommonBody : BlazeCard
{
    protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> AdditionalHoverTips =>
    [
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Basic.PlusTrain>(),
    ];

    [SavedProperty]
    public bool HasBeenPlayed { get; set; }
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    public CommonBody() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var firstPlay = !HasBeenPlayed;
        HasBeenPlayed = true;
        await BlazeMechanics.SwitchStance(context, Owner.Creature);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        if (firstPlay)
            await BlazeMechanics.StoreCandleCard(context, Owner, CombatState.CreateCard<PlusTrain>(Owner));
    }
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
