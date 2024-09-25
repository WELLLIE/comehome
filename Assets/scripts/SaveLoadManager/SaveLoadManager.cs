using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System.IO;

public class SaveLoadManager : Singleton<SaveLoadManager>
{
    private string jsonFolder;

    private List<ISaveable>saveableList = new List<ISaveable>();

    private Dictionary<string,GameSaveData>saveDataDict = new Dictionary<string,GameSaveData>();

    protected override void Awake()//用json的方法把它写成一个文件
    {
        base.Awake();
        jsonFolder = Application.persistentDataPath + "/Save/";

    }

    private void OnEnable()//实现开始游戏时
    {
        EventHandler.StartNewGameEvent += OnStartNewGame;
    }

    private void OnDisable()
    {
        EventHandler.StartNewGameEvent -= OnStartNewGame;
    }

    private void OnStartNewGame(int obj)
    {
        var resultPath = jsonFolder + "data.sav";
        if(File.Exists(resultPath))
        {
            File.Delete(resultPath);
        }
    }

    public void Register(ISaveable saveable)
    {
        saveableList.Add(saveable);
    }

    public void Save()
    {
         saveDataDict.Clear();
        foreach(var saceable in saveableList)
        {
            saveDataDict.Add(saceable.GetType().Name, saceable.GenerateSaveData());
        }
        var resultPath = jsonFolder + "data.sav";

        var jsonDate = JsonConvert.SerializeObject(saveDataDict, Formatting.Indented);

        if(!File.Exists(resultPath))
        {
            Directory.CreateDirectory(jsonFolder);
        }

        File.WriteAllText(resultPath, jsonDate);
    }

    public void Load()
    {
        var resultPath = jsonFolder + "data.sav";
        if (!File.Exists(resultPath)) return;
        var stringData = File.ReadAllText(resultPath);
        var jsonData = JsonConvert.DeserializeObject<Dictionary<string,GameSaveData>>(stringData);
        foreach (var saveable in saveableList)
        {
            saveable.RestoreGameData(jsonData[saveable.GetType().Name]);
        }
    }
}
