using Godot;
using System.Collections.Generic;
using System.Linq;
using Blaze.Scripts.Characters;
using Blaze.Scripts.Data;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Random;
using STS2RitsuLib.Utils;
using STS2RitsuLib;

namespace Blaze.Scripts;

public partial class BlazeSkinSelectPanel : Control
{
	[Export] public bool CasterForm { get; set; }
	[Export] private Label _skinNameLabel;
	[Export] private TextureButton _leftBtn;
	[Export] private TextureButton _rightBtn;
	[Export] private Button _confirmBtn;

	[Export] private Node2D _SpineSprite1;
	[Export] private Node2D _SpineSprite2;
	[Export] private Node2D _SpineSprite3;

	private List<BlazeCharacterSkinData> _skins;
	public static int _currentIndex;
	private Node _currentModel;

	public override void _Ready()
{
	// 按节点名递归查找，支持任意嵌套层级
	
	_skinNameLabel = FindChild("SkinName", true) as Label;
	_leftBtn = FindChild("Previous", true) as TextureButton;
	_rightBtn = FindChild("Next", true) as TextureButton;
	_SpineSprite1 = FindChild(CasterForm ? "BlazeCaster1Model" : "BlazeGuard1Model", true) as Node2D;
	_SpineSprite2 = FindChild(CasterForm ? "BlazeCaster2Model" : "BlazeGuard2Model", true) as Node2D;
	_SpineSprite3 = FindChild(CasterForm ? "BlazeCaster3Model" : "BlazeGuard3Model", true) as Node2D;
	
	
	
	 // 可选，没有就不崩

	// 安全检查
	if (_SpineSprite1 == null || _SpineSprite2 == null || _SpineSprite3 == null) { GD.PushError("[SkinSelectPanel] 找不到皮肤模型"); return; }
	if (_skinNameLabel == null) { GD.PushError("[SkinPreviewPanel] 找不到 SkinNameLabel"); return; }
	if (_leftBtn == null) { GD.PushError("[SkinPreviewPanel] 找不到 LeftBtn"); return; }
	if (_rightBtn == null) { GD.PushError("[SkinPreviewPanel] 找不到 RightBtn"); return; }
	

	_skins = CasterForm ? Scripts.Characters.Blaze.CasterSkins : Scripts.Characters.Blaze.GuardSkins;
	var saved = RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data");
_currentIndex = Math.Clamp(CasterForm ? saved.CasterSkinIndex : saved.SelectedSkinIndex, 0, _skins.Count - 1);
	if (_currentIndex < 0) _currentIndex = 0;

	_leftBtn.Pressed += () => ChangeSkin(-1);
	_rightBtn.Pressed += () => ChangeSkin(1);
	

	Refresh();
}

	

	private void ChangeSkin(int delta)
	{
		_currentIndex = (_currentIndex + delta + _skins.Count) % _skins.Count;
		Scripts.Characters.Blaze.selectedSkinIndex = _currentIndex;
		var store = RitsuLibFramework.GetDataStore("Blaze");

		// 使用内置的 Modify 闭包函数进行修改，它能确保状态的线程一致性
		store.Modify<SkinData>("skin_data", data => 
		{
			if (CasterForm) data.CasterSkinIndex = _currentIndex;
            else data.SelectedSkinIndex = _currentIndex;
            data.PreviewCaster = CasterForm;
	
		});

// 你必须手动调用，否则不会保存。
		store.Save("skin_data");
		Refresh();
	}

	private void Refresh()
	{
		var skin = _skins[_currentIndex];
		_skinNameLabel.Text = skin.Name;
		_SpineSprite1.Visible = false;
		_SpineSprite2.Visible = false;
		_SpineSprite3.Visible = false;
		
		

		if (_currentIndex == 0)
		{
			_SpineSprite1.Visible = true;
			_SpineSprite2.Visible = false;
			_SpineSprite3.Visible = false;
		}
		if (_currentIndex == 1)
		{
			_SpineSprite2.Visible = true;
			_SpineSprite1.Visible = false;
			_SpineSprite3.Visible = false;
			_currentModel = _SpineSprite2;
		}
		if (_currentIndex == 2)
		{
			_SpineSprite3.Visible = true;
			_SpineSprite1.Visible = false;
			_SpineSprite2.Visible = false;
			_currentModel = _SpineSprite3;
		}

		if (_currentIndex == 0)
		{
			TryPlayIdle(_SpineSprite1);
		}
		if (_currentIndex == 1)
		{
			TryPlayIdle(_SpineSprite2);
		}
		if (_currentIndex == 2)
		{
			TryPlayIdle(_SpineSprite3);
		}
		
	}

	

	private void TryPlayIdle(Node model)
	{
		foreach (var spine in model.GetChildren(true).OfType<Node2D>().Where(n => n.GetClass() == "SpineSprite"))
		{
			var animState = new MegaSprite(spine).GetAnimationState();
			// Set the animation; API may not return the track entry directly
			animState.SetAnimation("Idle", true, 0);
			// Try to get the current track entry at track 0 and randomize its time if available
			var trackEntry = animState.GetCurrent(0);
			trackEntry?.SetTrackTime(trackEntry.GetAnimationEnd() * Rng.Chaotic.NextFloat());
		}
	}

	

	

	

}

