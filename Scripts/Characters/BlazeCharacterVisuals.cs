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

	public override void _Ready()
	{
		base._Ready();
		_combatCreature = GetParentOrNull<NCreature>();
		if (_combatCreature?.Entity.Player?.Character is not Blaze) return;
		_combatCreature.Entity.PowerApplied += OnStanceChanged;
		_combatCreature.Entity.PowerRemoved += OnStanceChanged;
		RefreshForm();
	}

	public override void _ExitTree()
	{
		if (_combatCreature != null && GodotObject.IsInstanceValid(_combatCreature))
		{
			_combatCreature.Entity.PowerApplied -= OnStanceChanged;
			_combatCreature.Entity.PowerRemoved -= OnStanceChanged;
		}
		base._ExitTree();
	}

	private void OnStanceChanged(MegaCrit.Sts2.Core.Models.PowerModel _) 
	{
		if (_combatCreature?.Entity.Player != null)
		{
			BlazeRunState.CaptureStance(_combatCreature.Entity);
		}

		if (_refreshQueued) return;
		_refreshQueued = true;
		Callable.From(() =>
		{
			_refreshQueued = false;
			if (IsInsideTree()) RefreshForm();
		}).CallDeferred();
	}

	private void RefreshForm()
	{
		if (_combatCreature == null || SpineBody == null) return;
		var player = _combatCreature.Entity.Player;
		if (player == null) return;
		bool caster = _combatCreature.Entity.GetPower<CasterStancePower>() != null || BlazeRunState.IsCaster(player);
		if (_combatCreature.Entity.GetPower<GuardStancePower>() != null)
		{
			caster = false;
		}
		var data = RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data");
		int index = Math.Clamp(caster ? data.CasterSkinIndex : data.SelectedSkinIndex, 0, 2) + 1;
		string form = caster ? "caster" : "guard";
		// Replacing the skeleton keeps the original scene node's scale. Apply the
		// selected skin's authored scale explicitly so caster3 does not inherit
		// the larger guard scale when switching forms in combat.
		if (Body != null)
		{
			float scale = caster && index == 3 ? 0.75f : 1.5f;
			Body.Scale = Vector2.One * scale;
		}
		string path = $"res://Blaze/images/char/default/{form}{index}.tres";
		var skeletonResource = PreloadManager.Cache.GetAsset<Resource>(path);
		SpineBody.SetSkeletonDataRes(new MegaSkeletonDataResource(Variant.From(skeletonResource)));
		if (_combatCreature.Entity.GetPower<AmmunitionPower>() != null && BlazeRunState.IsCaster(player))
		{
			_combatCreature.SetAnimationTrigger("Skill_3_Loop");
		}
		else
		{
			_combatCreature.SetAnimationTrigger("Idle");
		}
	}
}
