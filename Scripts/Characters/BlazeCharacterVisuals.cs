using Blaze.Scripts.Data;
using Blaze.Scripts.Powers;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Models;
using Blaze.Scripts.Mechanics;
using STS2RitsuLib;

namespace Blaze.Scripts.Characters;

public partial class BlazeCharacterVisuals : NCreatureVisuals
{
    private NCreature? _combatCreature;
    private bool _refreshQueued;
    private string? _loadedSkeletonPath;

    public override void _Ready()
    {
        base._Ready();
        _combatCreature = GetParentOrNull<NCreature>();
        if (_combatCreature?.Entity.Player?.Character is not Blaze) return;

        _combatCreature.Entity.PowerApplied += OnStanceChanged;
        _combatCreature.Entity.PowerRemoved += OnStanceChanged;
        PreloadCurrentForms();
        RefreshForm();
    }

    public override void _ExitTree()
    {
        if (_combatCreature != null && IsInstanceValid(_combatCreature))
        {
            _combatCreature.Entity.PowerApplied -= OnStanceChanged;
            _combatCreature.Entity.PowerRemoved -= OnStanceChanged;
        }
        base._ExitTree();
    }

    private void OnStanceChanged(PowerModel power)
    {
        if (power is not GuardStancePower and not CasterStancePower and not AmmunitionPower)
            return;

        if (_combatCreature?.Entity.Player != null)
            BlazeRunState.CaptureStance(_combatCreature.Entity);

        if (_refreshQueued) return;
        _refreshQueued = true;
        Callable.From(() =>
        {
            _refreshQueued = false;
            if (IsInsideTree()) RefreshForm();
        }).CallDeferred();
    }

    private void PreloadCurrentForms()
    {
        var player = _combatCreature?.Entity.Player;
        if (player == null) return;

        var data = RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data");
        var guard = Blaze.GuardSkins[Math.Clamp(data.SelectedSkinIndex, 0, Blaze.GuardSkins.Count - 1)];
        var caster = Blaze.CasterSkins[Math.Clamp(data.CasterSkinIndex, 0, Blaze.CasterSkins.Count - 1)];
        PreloadManager.Cache.GetAsset<Resource>(GetSkeletonPath(false, guard));
        PreloadManager.Cache.GetAsset<Resource>(GetSkeletonPath(true, caster));
    }

    private static string GetSkeletonPath(bool caster, BlazeCharacterSkinData skin)
    {
        var form = caster ? "caster" : "guard";
        var index = skin.Id[^1];
        return $"res://Blaze/images/char/default/{form}{index}.tres";
    }

    private void RefreshForm()
    {
        if (_combatCreature == null || SpineBody == null) return;
        var player = _combatCreature.Entity.Player;
        if (player == null) return;

        var casterPower = _combatCreature.Entity.GetPower<CasterUpgradePower>()
            ?? _combatCreature.Entity.GetPower<CasterStancePower>();
        var guardPower = _combatCreature.Entity.GetPower<GuardUpgradePower>()
            ?? _combatCreature.Entity.GetPower<GuardStancePower>();
        var caster = casterPower != null || (guardPower == null && BlazeRunState.IsCaster(player));
        var skin = Blaze.GetSelectedSkin(caster);
        var path = GetSkeletonPath(caster, skin);

        if (Body != null)
            Body.Scale = Vector2.One * skin.Scale;

        if (_loadedSkeletonPath != path)
        {
            var skeletonResource = PreloadManager.Cache.GetAsset<Resource>(path);
            SpineBody.SetSkeletonDataRes(new MegaSkeletonDataResource(Variant.From(skeletonResource)));
            _loadedSkeletonPath = path;
        }

        if (_combatCreature.Entity.GetPower<AmmunitionPower>() != null && caster)
            _combatCreature.SetAnimationTrigger("Skill_3_Loop");
        else
            _combatCreature.SetAnimationTrigger("Idle");
    }
}
