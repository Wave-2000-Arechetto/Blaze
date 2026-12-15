

using Blaze.Scripts.Pools;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using Blaze.Scripts.Relics;
using Blaze.Scripts.Cards.Basic;
using MegaCrit.Sts2.Core.Combat;

using System.Dynamic;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Rooms;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Interop.AutoRegistration;
using Blaze.Scripts.Data;
using STS2RitsuLib;

namespace Blaze.Scripts.Characters;

[RegisterCharacter]
public class Blaze : ModCharacterTemplate<BlazeCardPool, BlazeRelicPool, BlazePotionPool>
{

    public static int selectedSkinIndex;
    public override Color NameColor => new(0.42f,0.42f,1f);

    public override bool RequiresEpochAndTimeline => false;


    public override Color EnergyLabelOutlineColor => new(0.50f, 0.35f, 0.12f);

    public override Color MapDrawingColor => Colors.Red;

    public override CharacterGender Gender => CharacterGender.Feminine;

    public override int StartingHp => 80;

    public override int StartingGold => 99;

    public override float AttackAnimDelay => 0f;
    public override float CastAnimDelay => 0f;

    public static readonly List<BlazeCharacterSkinData> GuardSkins = new()
    {
        new("guard1", "近卫1", "res://Blaze/scenes/BlazeGuard1Model.tscn"),
        new("guard2", "近卫2", "res://Blaze/scenes/BlazeGuard2Model.tscn"),
        new("guard3", "近卫3", "res://Blaze/scenes/BlazeGuard3Model.tscn")
    };
    public static readonly List<BlazeCharacterSkinData> CasterSkins = new()
    {
        new("caster1", "术师1", "res://Blaze/scenes/BlazeCaster1Model.tscn"),
        new("caster2", "术师2", "res://Blaze/scenes/BlazeCaster2Model.tscn"),
        new("caster3", "术师3", "res://Blaze/scenes/BlazeCaster3Model.tscn")
    };
    public static List<BlazeCharacterSkinData> Skins => GuardSkins;
    public static BlazeCharacterSkinData SelectedSkin { get; set; } = GuardSkins[0];
    public static BlazeCharacterSkinData GetSelectedSkin(bool caster)
    {
        var data = RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data");
        return caster ? CasterSkins[Math.Clamp(data.CasterSkinIndex, 0, 2)]
            : GuardSkins[Math.Clamp(data.SelectedSkinIndex, 0, 2)];
    }
    // Character selection uses the form being previewed; combat stance logic remains independent.
    public override string CustomVisualsPath => GetSelectedSkin(
        RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data").PreviewCaster).ModelPath;
    // 卡牌拖尾路径。
    // public override string CustomTrailPath => "res://scenes/vfx/card_trail_ironclad.tscn";
    // 人物头像路径。
    public override string CustomIconTexturePath => "res://blaze.png";
    // 人物头像2号。
    public override string CustomIconPath => "res://Blaze/scenes/Blaze.tscn";
    // 能量表盘tscn路径。要自定义见下。
    public override string CustomEnergyCounterPath => "res://Blaze/scenes/EnergyPanel.tscn";
    // 篝火休息动画。
    public override string CustomRestSiteAnimPath
    {
        get
        {
            switch (RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data").SelectedSkinIndex)
            {
                case 0:
                return "res://Blaze/scenes/BlazeRestModel.tscn";
                
                case 1:
                return "res://Blaze/scenes/BlazeShiningRestModel.tscn";

                case 2:
                return "res://Blaze/scenes/BlazeSaleRestModel.tscn";
            }
        
            return "res://Blaze/scenes/BlazeRestModel.tscn";
        }
    }
    // 商店人物动画。
    public override string CustomMerchantAnimPath
    {
        get
        {
            switch (RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data").SelectedSkinIndex)
            {
                case 0:
                return "res://Blaze/scenes/BlazeMerchantModel.tscn";
                
                case 1:
                return "res://Blaze/scenes/BlazeShiningMerchantModel.tscn";

                case 2:
                return "res://Blaze/scenes/BlazeSaleMerchantModel.tscn";
            }
        
            return "res://Blaze/scenes/BlazeMerchantModel.tscn";
        }
    }

    public string CustomPaperAnimPath
    {
        get
        {
            switch (RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data").SelectedSkinIndex)
            {
                case 0:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_paper.png";
                
                case 1:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_paper_shining.png";

                case 2:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_paper_sale.png";
            }
        
            return "res://Blaze/images/hands/multiplayer_hand_blaze_paper.png";
        }
    }

    public string CustomScissorsAnimPath
    {
        get
        {
            switch (RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data").SelectedSkinIndex)
            {
                case 0:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_scissors.png";
                
                case 1:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_scissors_shining.png";

                case 2:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_scissors_sale.png";
            }
        
            return "res://Blaze/images/hands/multiplayer_hand_blaze_scissors.png";
        }
    }

    public string CustomRockAnimPath
    {
        get
        {
            switch (RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data").SelectedSkinIndex)
            {
                case 0:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_rock.png";
                
                case 1:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_rock_shining.png";

                case 2:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_rock_sale.png";
            }
        
            return "res://Blaze/images/hands/multiplayer_hand_blaze_rock.png";
        }
    }

    public string CustomPointAnimPath
    {
        get
        {
            switch (RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data").SelectedSkinIndex)
            {
                case 0:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_point.png";
                
                case 1:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_point_shining.png";

                case 2:
                return "res://Blaze/images/hands/multiplayer_hand_blaze_point_sale.png";
            }
        
            return "res://Blaze/images/hands/multiplayer_hand_blaze_point.png";
        }
    }
    

    // 人物选择背景。
    public override string CustomCharacterSelectBgPath => "res://Blaze/scenes/BlazeSelectBg.tscn";
    // 人物选择图标。
    public override string CustomCharacterSelectIconPath => "res://Blaze/images/icon/char_select_Blaze.png";
    // 人物选择图标-锁定状态。
    public override string CustomCharacterSelectLockedIconPath => "res://Blaze/images/icon/char_select_Blaze_locked.png";
    // 人物选择过渡动画。
    //public override string CustomCharacterSelectTransitionPath => "res://blaze.png";
    // 地图上的角色标记图标、表情轮盘上的角色头像
    // public override string CustomMapMarkerPath => null;
    // 攻击音效
    public override string CustomAttackSfx => "res://Blaze/audio/p_atk_blaze_s.wav";
    // 施法音效
    // public override string CustomCastSfx => null;
    // 死亡音效
    // public override string CustomDeathSfx => null;
    // 角色选择音效
    // public override string CharacterSelectSfx => null;
    // 过渡音效。这个不能删。
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

    public override CharacterAssetProfile AssetProfile => CharacterAssetProfiles.Merge(
        CharacterAssetProfiles.Ironclad(),
        new(
            Scenes: new(
                // 人物模型tscn路径。
                VisualsPath: CustomVisualsPath,
                // 能量表盘tscn路径。
                EnergyCounterPath: "res://Blaze/scenes/EnergyPanel.tscn",
                // 商店人物场景。
                MerchantAnimPath: CustomMerchantAnimPath,
                // 篝火休息场景。
                RestSiteAnimPath: CustomRestSiteAnimPath
            ),
            Ui: new(
                // 人物头像路径。
                IconTexturePath: "res://blaze.png",
                // 人物头像2号。
                // IconPath: "res://scenes/ui/character_icons/ironclad_icon.tscn",
                // 人物选择背景。
                CharacterSelectBgPath: "res://Blaze/scenes/BlazeSelectBg.tscn",
                // 人物选择图标。
                CharacterSelectIconPath: "res://Blaze/images/icon/char_select_Blaze.png",
                // 人物选择图标-锁定状态。
                CharacterSelectLockedIconPath: "res://Blaze/images/icon/char_select_Blaze_locked.png"
                // 人物选择过渡动画。
                // CharacterSelectTransitionPath: "res://materials/transitions/ironclad_transition_mat.tres",
                // 地图上的角色标记图标、表情轮盘上的角色头像
                // MapMarkerPath: null
            ),
            Vfx: new(
                // 卡牌拖尾场景。
                // TrailPath: "res://scenes/vfx/card_trail_ironclad.tscn"
            ),
            Audio: new(
                // 攻击音效
                AttackSfx: "res://Blaze/audio/p_atk_blaze_s.wav",
                // 施法音效
                CastSfx: null,
                // 死亡音效
                DeathSfx: null,
                // 角色选择音效
                CharacterSelectSfx: null,
                // 过渡音效
                CharacterTransitionSfx: "event:/sfx/ui/wipe_ironclad"
            ),
            Multiplayer: new(
                // 多人模式-手指。
                ArmPointingTexturePath: CustomPointAnimPath,
                // 多人模式剪刀石头布-石头。
                ArmRockTexturePath: CustomRockAnimPath,
                // 多人模式剪刀石头布-布。
                ArmPaperTexturePath: CustomPaperAnimPath,
                // 多人模式剪刀石头布-剪刀。
                ArmScissorsTexturePath: CustomScissorsAnimPath
            )));
    
    public override List<string> GetArchitectAttackVfx() => [
        "vfx/vfx_attack_blunt",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_attack_slash",
        "vfx/vfx_bloody_impact",
        "vfx/vfx_rock_shatter"
    ];

    
    protected override IEnumerable<StartingDeckEntry> StartingDeckEntries => [
        new(typeof(StrikeBlaze), 5),
        new(typeof(DefendBlaze), 5),
        new(typeof(ToCandle), 1),
        new(typeof(ChangeWeapon), 1)
    ];

    




    protected override IEnumerable<Type> StartingRelicTypes => [
        typeof(MeltPoint),

    ];

    protected override CreatureAnimator? SetupCustomCreatureAnimator(MegaSprite controller)
{
    var idle = new AnimState("Idle", isLooping: true);
    var cast = new AnimState("Skill_1") { NextState = idle };
    var attack = new AnimState("Attack") { NextState = idle };
    var dead = new AnimState("Die");
    var skill = new AnimState("Skill_2_Loop") { NextState = idle };
    var relaxed = new AnimState("Idle", isLooping: true);
    relaxed.AddBranch("Idle", idle);

    var animator = new CreatureAnimator(idle, controller);
    animator.AddAnyState("Idle", idle);
    animator.AddAnyState("Dead", dead);
    animator.AddAnyState("Hit", idle);
    animator.AddAnyState("Attack", attack);
    animator.AddAnyState("Cast", cast);
    animator.AddAnyState("Skill_3", skill);
    animator.AddAnyState("Relaxed", relaxed);
    return animator;
}

}
