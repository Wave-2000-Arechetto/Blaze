using Godot;
using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;

namespace Blaze.Scripts.UI;

// Read-only view: displaying or inspecting a card never changes the candle state.
public partial class BlazeCandlePileScreen : Control, ICapstoneScreen
{
    private CandleState _state = null!;
    private readonly List<CardModel> _cards = [];
    private readonly List<NGridCardHolder> _holders = [];
    private Control _content = null!;
    private ScrollContainer _scroll = null!;
    private Label _title = null!;
    private Label _empty = null!;
    private NBackButton _back = null!;
    private bool _refreshQueued;
    private NInspectCardScreen? _inspect;

    public NetScreenType ScreenType => NetScreenType.SimpleCardsView;
    public bool UseSharedBackstop => true;
    public Control DefaultFocusedControl => _back;

    public static BlazeCandlePileScreen Create(Player player) => new()
    {
        Name = "BlazeCandlePileScreen",
        _state = BlazeRunState.For(player.Creature)
    };

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var background = new ColorRect { Color = new Color(0.07f, 0.045f, 0.035f, 0.95f) };
        AddChild(background);
        background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _title = new Label { HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        _title.AddThemeFontSizeOverride("font_size", 38);
        _title.AddThemeColorOverride("font_color", new Color(1f, 0.8f, 0.4f));
        AddChild(_title);
        _title.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide);
        _title.OffsetTop = 36;
        _title.OffsetBottom = 94;
        _scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        AddChild(_scroll);
        _scroll.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _scroll.OffsetLeft = 100;
        _scroll.OffsetRight = -100;
        _scroll.OffsetTop = 125;
        _scroll.OffsetBottom = -120;
        _content = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _scroll.AddChild(_content);
        _empty = new Label
        {
            Text = "燃烛台中暂无卡牌",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _empty.AddThemeFontSizeOverride("font_size", 28);
        _content.AddChild(_empty);
        _back = PreloadManager.Cache.GetScene("res://scenes/ui/back_button.tscn").Instantiate<NBackButton>();
        _back.Connect(NButton.SignalName.Released, Callable.From<NButton>(_ => NCapstoneContainer.Instance?.Close()));
        AddChild(_back);
        _back.Enable();
        _scroll.Resized += LayoutCards;
        _state.Changed += QueueRefresh;
        RefreshCards();
    }

    private void QueueRefresh()
    {
        if (_refreshQueued) return;
        _refreshQueued = true;
        Callable.From(() =>
        {
            _refreshQueued = false;
            if (IsInsideTree()) RefreshCards();
        }).CallDeferred();
    }

    private void RefreshCards()
    {
        foreach (var holder in _holders)
        {
            _content.RemoveChild(holder);
            holder.QueueFree();
        }
        _holders.Clear();
        _cards.Clear();
        _cards.AddRange(_state.Cards);
        _title.Text = $"燃烛台（{_cards.Count}）";
        _empty.Visible = _cards.Count == 0;
        foreach (var model in _cards)
        {
            var card = NCard.Create(model, ModelVisibility.Visible);
            if (card == null) continue;
            var holder = NGridCardHolder.Create(card);
            if (holder == null) { card.QueueFree(); continue; }
            _content.AddChild(holder);
            holder.Connect(NCardHolder.SignalName.Pressed, Callable.From<NCardHolder>(Inspect));
            holder.Connect(NCardHolder.SignalName.AltPressed, Callable.From<NCardHolder>(Inspect));
            card.UpdateVisuals(PileType.Exhaust, CardPreviewMode.Normal);
            _holders.Add(holder);
        }
        LayoutCards();
    }

    private void LayoutCards()
    {
        var cardSize = NCard.defaultSize * NCardHolder.smallScale;
        float cellWidth = cardSize.X + 45;
        float cellHeight = cardSize.Y + 55;
        float width = Mathf.Max(cellWidth, _scroll.Size.X - 24);
        int columns = Mathf.Max(1, (int)(width / cellWidth));
        float left = (width - columns * cellWidth) / 2;
        for (int i = 0; i < _holders.Count; i++)
            _holders[i].Position = new Vector2(left + (i % columns + 0.5f) * cellWidth, 30 + (i / columns + 0.5f) * cellHeight);
        _content.CustomMinimumSize = new Vector2(0, Mathf.Max(200, Mathf.Ceil((float)_holders.Count / columns) * cellHeight + 60));
        _empty.Position = new Vector2(0, 70);
        _empty.Size = new Vector2(width, 60);
    }

    private void Inspect(NCardHolder holder)
    {
        if (holder.CardModel == null || NGame.Instance == null) return;
        int index = _cards.IndexOf(holder.CardModel);
        if (index < 0) return;
        _back.Disable();
        if (_inspect != null) _inspect.VisibilityChanged -= OnInspectVisibilityChanged;
        _inspect = NGame.Instance.GetInspectCardScreen();
        _inspect.VisibilityChanged += OnInspectVisibilityChanged;
        _inspect.Open(_cards.ToList(), index, false);
    }

    private void OnInspectVisibilityChanged()
    {
        if (_inspect is { Visible: false }) _back.Enable();
    }

    public void AfterCapstoneOpened() => Visible = true;
    public void AfterCapstoneClosed() { Visible = false; QueueFree(); }
    public override void _ExitTree()
    {
        _state.Changed -= QueueRefresh;
        if (GodotObject.IsInstanceValid(_inspect)) _inspect!.VisibilityChanged -= OnInspectVisibilityChanged;
    }
}
