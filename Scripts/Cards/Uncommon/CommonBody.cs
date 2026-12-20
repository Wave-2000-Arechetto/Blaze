using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class CommonBody : BlazeCard
{

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(BlazeKeywords.ChangeStanceKeyword),
        HoverTipFactory.FromPower<GuardStancePower>(),
        HoverTipFactory.FromPower<CasterStancePower>(),
        HoverTipFactory.FromCard<PlusTrain>(),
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
