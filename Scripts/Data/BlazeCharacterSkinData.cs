namespace Blaze.Scripts.Data;

public class BlazeCharacterSkinData
{
    public string Id { get; }
    public string Name { get; }
    public string ModelPath { get; }
    public float Scale { get; }

    public BlazeCharacterSkinData(string id, string name, string path, float scale)
    {
        Id = id;
        Name = name;
        ModelPath = path;
        Scale = scale;
    }
}
