using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
namespace Blaze.Scripts.Cards.Common;
[RegisterCard(typeof(BlazeCardPool))]
public sealed class Basic : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, MegaCrit.Sts2.Core.ValueProps.ValueProp.Move)];
    public Basic() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        foreach (var pileType in new[] { PileType.Draw, PileType.Discard, PileType.Hand })
        {
            foreach (var card in pileType.GetPile(Owner).Cards.ToList())
            {
                if ((card.Tags.Contains(CardTag.Strike) || card.Tags.Contains(CardTag.Defend)) && !card.IsUpgraded)
                    CardCmd.Upgrade(card);
            }
        }
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
