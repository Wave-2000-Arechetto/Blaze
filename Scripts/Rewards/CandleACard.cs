using System.Threading.Tasks;
using Blaze.Scripts;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
using MegaCrit.Sts2.Core.Rewards;
using STS2RitsuLib.Combat.Rewards;
using STS2RitsuLib.Keywords;

namespace MyMod.Scripts.Rewards;

public class CandleACardReward : ModCustomReward
{
    // 必须保留的构造函数；把所属玩家传给底层的 Reward 基类
    public CandleACardReward(Player player) : base(player) { }

    // 【必须】使用你注册得到的 RewardType
    public override RewardType ModRewardType => Entry.CandleRewardType;

    // 【可选】图标资源路径。如果返回null就只显示空白容器
    protected override string? RewardIconPath => "res://MyMod/images/rewards/token.png";

    // 【可选】描述文本所在的 LocTable 文件名（默认 gameplay_ui）
    // protected override string DescriptionLocTable => "gameplay_ui";

    // 【可选】描述 Key；不写默认会用注册时分配的 ID（这里是 MYMOD_REWARD_TOKEN）
    // protected override string DescriptionLocKey => "MYMOD_REWARD_TOKEN";

    // 【必须实现】标记奖励内容已被玩家查看过（例如卡牌或药水）。
    public override void MarkContentAsSeen()
    {
    }

    // 【必须实现】玩家点击这个奖励时执行的实际效果
    protected override async Task<bool> OnSelect()
    {
        foreach (
            CardModel item in await CardSelectCmd.FromDeckForRemoval(
                prefs: new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, 1),
                player: Player,
                filter: c => !c.HasModKeyword(BlazeKeywords.CandledKeyword)
            )
        )
        {
            BlazeStartCandle.MarkCandled(item);
            CardCmd.Preview(item);
        }

        // true：领取成功，UI 把这个选项消除
        // false：领取被取消（例如玩家在二次确认界面取消），按钮保留
        return true;
    }
}