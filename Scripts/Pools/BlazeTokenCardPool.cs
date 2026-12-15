using STS2RitsuLib.Scaffolding.Content;

namespace Blaze.Scripts.Pools;

public sealed class BlazeTokenCardPool : TypeListCardPoolModel
{
    public override string Title => "无色衍生牌";
    public override Godot.Color DeckEntryCardColor => Godot.Colors.Gray;
    public override bool IsColorless => true;
    public override string EnergyColorName => "Blaze";
}
