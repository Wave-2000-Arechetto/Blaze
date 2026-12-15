using Blaze.Scripts.Cards;
using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Cards.Curse;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Overload : BlazeCard
{
    protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> AdditionalHoverTips =>
    [
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Curse.CurseOriginium>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(20, ValueProp.Move)];
    public Overload() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var enemy in CombatState.HittableEnemies.ToList())
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(enemy).Execute(context);
        var curse = CombatState.CreateCard<CurseOriginium>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(curse, PileType.Draw, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6);
}
