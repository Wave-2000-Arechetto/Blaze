using Godot;
using STS2RitsuLib.Scaffolding.Content;

namespace Blaze.Scripts.Pools;

public class BlazeCardPool : TypeListCardPoolModel
{
    public override string Title => "顾烛煌";
    public override Color DeckEntryCardColor => new(0.86f, 0.38f, 0.16f);
    public override bool IsColorless => false;
    public override string EnergyColorName => "Blaze";
}
