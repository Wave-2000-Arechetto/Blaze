using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Beer : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Energy", 2)];
    public Beer() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override bool IsPlayable => base.IsPlayable && PileType.Hand.GetPile(Owner).Cards
        .Where(c => c != this && c.Id != Id)
        .All(c => !c.CanPlay());
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) => PlayerCmd.GainEnergy((int)DynamicVars["Energy"].BaseValue, Owner);
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
