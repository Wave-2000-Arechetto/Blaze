// Blaze/Scripts/Data/CharacterSkinData.cs
namespace Blaze.Scripts.Data;

public class BlazeCharacterSkinData
{
    public string Id { get; }
    public string Name { get; }
    public string ModelPath { get; }

    public BlazeCharacterSkinData(string id, string name, string path)
    {
        Id = id; Name = name; ModelPath = path;
    }
}