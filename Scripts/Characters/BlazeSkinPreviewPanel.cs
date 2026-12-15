using Blaze.Scripts.Characters;
using Blaze.Scripts.Data;
using Godot;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using STS2RitsuLib;

namespace Blaze.Scripts.Scenes;

public partial class BlazeSkinPreviewPanel : Control
{
    [Export] public bool CasterForm { get; set; }

    private Label _skinName = null!;
    private SubViewport _viewport = null!;
    private Node2D _previewRoot = null!;
    private readonly List<Node2D> _models = [];
    private int _currentIndex;

    public override void _Ready()
    {
        _skinName = GetNode<Label>("SkinName");
        _viewport = GetNode<SubViewport>("Preview/Viewport");
        _previewRoot = GetNode<Node2D>("Preview/Viewport/ModelRoot");
        for (var i = 1; i <= 3; i++)
            _models.Add(_previewRoot.GetNode<Node2D>($"Model{i}"));
        GetNode<TextureButton>("Previous").Pressed += () => ChangeSkin(-1);
        GetNode<TextureButton>("Next").Pressed += () => ChangeSkin(1);

        var data = RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data");
        _currentIndex = CasterForm ? data.CasterSkinIndex : data.SelectedSkinIndex;
        RitsuLibFramework.GetDataStore("Blaze").Modify<SkinData>("skin_data", value =>
        {
            value.PreviewCaster = CasterForm;
        });
        Refresh();
    }

    private void ChangeSkin(int delta)
    {
        var skins = CasterForm ? global::Blaze.Scripts.Characters.Blaze.CasterSkins : global::Blaze.Scripts.Characters.Blaze.GuardSkins;
        _currentIndex = (_currentIndex + delta + skins.Count) % skins.Count;
        var store = RitsuLibFramework.GetDataStore("Blaze");
        store.Modify<SkinData>("skin_data", value =>
        {
            value.PreviewCaster = CasterForm;
            if (CasterForm)
                value.CasterSkinIndex = _currentIndex;
            else
                value.SelectedSkinIndex = _currentIndex;
        });
        store.Save("skin_data");
        Refresh();
    }

    private void Refresh()
    {
        var skins = CasterForm ? global::Blaze.Scripts.Characters.Blaze.CasterSkins : global::Blaze.Scripts.Characters.Blaze.GuardSkins;
        _skinName.Text = skins[_currentIndex].Name;
        for (var i = 0; i < _models.Count; i++)
        {
            _models[i].Visible = i == _currentIndex;
            if (_models[i].Visible)
                PlayIdle(_models[i]);
        }
        _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
    }

    private static void PlayIdle(Node model)
    {
        foreach (var spine in FindSpineSprites(model))
        {
            var animationState = new MegaSprite(spine).GetAnimationState();
            animationState.SetAnimation("Idle", true, 0);
        }
    }

    private static IEnumerable<Node2D> FindSpineSprites(Node node)
    {
        foreach (var child in node.GetChildren())
        {
            if (child is Node2D node2D && node2D.GetClass() == "SpineSprite")
                yield return node2D;

            foreach (var nested in FindSpineSprites(child))
                yield return nested;
        }
    }
}
