using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Friendship : BlazeCard
{
    protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> AdditionalHoverTips =>
    [
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Ace>(),
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Logos>(),
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Mantra>(),
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Raidian>(),
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Rosmontis>(),
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Sharp>(),
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Stormeye>(),
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Colorless.Touch>(),
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    
    public Friendship() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await BlazeGeneration.CandleOperator(context, Owner);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

