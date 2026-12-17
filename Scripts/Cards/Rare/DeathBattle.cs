using Blaze.Scripts.Cards;
using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Cards.Curse;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class DeathBattle : BlazeCard
{
    protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> AdditionalHoverTips =>
    [
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Curse.CurseFroze>(),
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2), new PowerVar<StrengthPower>(2), new CardsVar(2)];
    public DeathBattle() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.Damage(context, Owner.Creature, 5, ValueProp.Unblockable | ValueProp.Unpowered, Owner.Creature, this, play);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, DynamicVars["StrengthPower"].IntValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        await CardPileCmd.AddGeneratedCardToCombat(CombatState.CreateCard<CurseFroze>(Owner), PileType.Draw, Owner);
    }

    protected override void OnUpgrade() { 
        DynamicVars.Energy.UpgradeValueBy(1); 
        DynamicVars["StrengthPower"].UpgradeValueBy(1); 
        DynamicVars.Cards.UpgradeValueBy(1); 
    }
}
