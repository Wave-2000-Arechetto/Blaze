using STS2RitsuLib;
using STS2RitsuLib.Data;


namespace Blaze.Scripts.Data;

// 定义我们要保存的数据结构
public sealed class SkinData
{
    public int SelectedSkinIndex { get; set; } = 0;
    public int CasterSkinIndex { get; set; } = 0;
    public bool PreviewCaster { get; set; }
    
}

