using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using System.Collections.Generic;

public class TestSaveLoadScript : MonoBehaviour
{
    private string jsonFolder;
    private string filePath;

    private void Start()
    {
        jsonFolder = Path.Combine(Application.persistentDataPath, "TestData");
        filePath = Path.Combine(jsonFolder, "data.sav");

        // 测试保存数据
        Save();
        // 测试加载数据
        Load();
    }

    private void Save()
    {
        var saveDataDict = new Dictionary<string, string>
        {
            { "PlayerName", "TestPlayer" },
            { "Score", "100" }
        };

        var jsonData = JsonConvert.SerializeObject(saveDataDict, Formatting.Indented);

        if (!Directory.Exists(jsonFolder))
        {
            Directory.CreateDirectory(jsonFolder);
        }

        File.WriteAllText(filePath, jsonData);
        Debug.Log($"Data saved to: {filePath}");
    }

    private void Load()
    {
        if (!File.Exists(filePath))
        {
            Debug.LogWarning($"Save file not found: {filePath}");
            return;
        }

        var stringData = File.ReadAllText(filePath);
        var jsonData = JsonConvert.DeserializeObject<Dictionary<string, string>>(stringData);

        foreach (var entry in jsonData)
        {
            Debug.Log($"{entry.Key}: {entry.Value}");
        }
    }
}
