using Godot;
using STS2RitsuLib;
using Blaze.Scripts.Data;

namespace Blaze.Scripts.Scenes;

public partial class BlazeSkinSelectScreen : Control
{
    private Control? _activePanel;
    private bool _casterForm;

    public override void _Ready()
    {
        var guardTab = GetNode<Button>("GuardTab");
        var casterTab = GetNode<Button>("CasterTab");
        guardTab.Position = new Vector2(1550, 290);
        casterTab.Position = new Vector2(1804, 290);
        guardTab.Size = casterTab.Size = new Vector2(239, 40);
        GetNode<Button>("GuardTab").Pressed += () => ShowForm(false);
        GetNode<Button>("CasterTab").Pressed += () => ShowForm(true);
        var data = RitsuLibFramework.GetDataStore("Blaze").Get<SkinData>("skin_data");
        ShowForm(data.PreviewCaster);
    }

    private void ShowForm(bool caster)
    {
        _casterForm = caster;
        var store = RitsuLibFramework.GetDataStore("Blaze");
        store.Modify<SkinData>("skin_data", data => data.PreviewCaster = caster);
        store.Save("skin_data");

        _activePanel?.QueueFree();
        var scenePath = caster
            ? "res://Blaze/scenes/BlazeCasterSkinSelect.tscn"
            : "res://Blaze/scenes/BlazeGuardSkinSelect.tscn";
        var panel = ResourceLoader.Load<PackedScene>(scenePath).Instantiate<Control>();
        panel.Position = new Vector2(1900, 245);
        panel.Scale = Vector2.One;
        AddChild(panel);
        _activePanel = panel;
    }
}
