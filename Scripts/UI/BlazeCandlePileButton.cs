using Godot;
using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;

namespace Blaze.Scripts.UI;

public partial class BlazeCandlePileButton : Button
{
    private Player? _player;
    private CandleState? _state;

    public override void _Ready()
    {
        Text = "燃烛台  0";
        TooltipText = "查看燃烛台中的卡牌（按燃烛顺序）";
        AddThemeFontSizeOverride("font_size", 24);
        Modulate = new Color(1f, 0.8f, 0.4f);
        Pressed += Open;
    }

    public void Bind(Player player)
    {
        if (_state != null) _state.Changed -= Refresh;
        _player = player;
        _state = BlazeRunState.For(player.Creature);
        _state.Changed += Refresh;
        Visible = player.Character is Characters.Blaze;
        Refresh();
    }

    private void Refresh() => Text = $"燃烛台  {_state?.Cards.Count ?? 0}";

    private void Open()
    {
        if (_player != null && NCapstoneContainer.Instance is { } container)
            container.Open(BlazeCandlePileScreen.Create(_player));
    }

    public override void _ExitTree()
    {
        if (_state != null) _state.Changed -= Refresh;
    }
}
