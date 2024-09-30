using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System.IO;
using System.Linq.Expressions;

public class SaveLoadManager : Singleton<SaveLoadManager>
{
    private string jsonFolder;

    private List<ISaveable>saveableList = new List<ISaveable>();

    private Dictionary<string,GameSaveData>saveDataDict = new Dictionary<string,GameSaveData>();

    protected override void Awake()//用json的方法把它写成一个文件
    {
        base.Awake();
        jsonFolder = Application.persistentDataPath + "Save";

    }

    private void OnEnable()//实现开始游戏时
    {
        EventHandler.StartNewGameEvent += OnStartNewGame;
        EventHandler.gamecontinue += Oncontinue;
        EventHandler.gobacktomainMenu += OngobacktomainMenu;
    }

    private void OnDisable()
    {
        EventHandler.StartNewGameEvent -= OnStartNewGame;
        EventHandler.gamecontinue += Oncontinue;
        EventHandler.gobacktomainMenu += OngobacktomainMenu;
    }
    private void Oncontinue()
    {
       // Load();
    }
    private void OngobacktomainMenu()
    {
        //Save();
    }

    private void OnStartNewGame()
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

        Debug.Log("1");
        saveDataDict.Clear();
        foreach(var saceable in saveableList)
        {
            saveDataDict.Add(saceable.GetType().Name, saceable.GenerateSaveData());//用于将游戏数据和名字成对写入字典中
        }
        var resultPath = jsonFolder + "data.sav";
        Debug.Log(jsonFolder);
        var jsonDate = JsonConvert.SerializeObject(saveDataDict, Formatting.Indented);//序列化数据

        if(!File.Exists(resultPath))
        {
            Directory.CreateDirectory(jsonFolder);
        }
        Debug.Log(resultPath);
        File.WriteAllText(resultPath, jsonDate);//进行存储

    }

    public void Load()
    {
        var resultPath = jsonFolder + "data.sav";
        if (!File.Exists(resultPath)) return;
        var stringData = File.ReadAllText(resultPath);//直接读取位置中的数据
        var jsonData = JsonConvert.DeserializeObject<Dictionary<string,GameSaveData>>(stringData);//反序列化
        foreach (var saveable in saveableList)
        {
            saveable.RestoreGameData(jsonData[saveable.GetType().Name]);//再
        }
    }
}
