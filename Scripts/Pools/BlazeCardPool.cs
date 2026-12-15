using Godot;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Utils;

namespace Blaze.Scripts.Pools;

public class BlazeCardPool : TypeListCardPoolModel 
{
    public override string Title => "Blaze";

    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Blaze/images/energy_blaze.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Blaze/images/energy_blaze_big.png";

    public override string CardFrameMaterialPath => base.CardFrameMaterialPath;

    public override Color DeckEntryCardColor => new(0.97f, 0.78f, 0.05f);

    public override bool IsColorless => false;

    public override string EnergyColorName => "Blaze";

    private static readonly Material? _poolFrameMaterial = MaterialUtils.CreateUnmodulatedHsvShaderMaterial();

    public override Material? PoolFrameMaterial => _poolFrameMaterial;
        
    

    
}
