using System.Text.Json;

namespace TowerSystem;

public static class Storage
{
    private const string FilePath = "tower.json";

    public static List<Tower> LoadTowers(string path)
    {
        if (!File.Exists(path))
        {
            return new List<Tower>();
        }
        string json = File.ReadAllText(path);
        List<Tower> tower = JsonSerializer.Deserialize<List<Tower>>(json) ?? new List<Tower>();
        return tower;
    }
    
    public static void SaveTower(List<Tower> towers, string path)
    {
        
        string json = JsonSerializer.Serialize(towers, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(path, json);
    }
}
