using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour, ISaveable
{
    private Dictionary<ItemName,bool>itemAvailableDict = new Dictionary<ItemName,bool>();

    private Dictionary<string,bool>interactiveStateDict = new Dictionary<string,bool>();

    private Dictionary<string, bool> MultipleInteractionsDict = new Dictionary<string, bool>();

    private void Start()//所有的注册方法都放到start去执行
    {
        ISaveable saveable = this;
        saveable.SaveableRegister();
    }

    private void OnEnable()
    {
        EventHandler.BeforeSceneUnloadEvent += OnBeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
        EventHandler.UpdateUIEvent += OnUpdateUIEvent;
    }

    private void OnDisable()
    {
        EventHandler.BeforeSceneUnloadEvent -= OnBeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
        EventHandler.UpdateUIEvent -= OnUpdateUIEvent;
    }

    private void OnBeforeSceneUnloadEvent()
    {
        foreach (var item in FindObjectsOfType<Item>())
        {
            if (!itemAvailableDict.ContainsKey(item.itemName))
            {
                itemAvailableDict.Add(item.itemName, true);
            }
        }

        foreach (var item in FindObjectsOfType<interactive>())
        {
            if (interactiveStateDict.ContainsKey(item.name))
            {
                interactiveStateDict[item.name] = item.isDone;
            }
            else
            {
                interactiveStateDict.Add(item.name, item.isDone);
            }
        }

        foreach (var item in FindObjectsOfType<MultipleInteractions>())
        {
            if (MultipleInteractionsDict.ContainsKey(item.name))
            {
                MultipleInteractionsDict[item.name] = item.isDone;
            }
            else
            {
                MultipleInteractionsDict.Add(item.name, item.isDone);
            }
        }
    }
        private void OnAfterSceneLoadedEvent()
        {
            foreach (var item in FindObjectsOfType<Item>())
            {
                if (!itemAvailableDict.ContainsKey(item.itemName))
                {
                    itemAvailableDict.Add(item.itemName, true);
                }
                else
                {
                    item.gameObject.SetActive(itemAvailableDict[item.itemName]);
                }

            }
            foreach (var item in FindObjectsOfType<interactive>())
            {
                if (interactiveStateDict.ContainsKey(item.name))
                {
                    item.isDone = interactiveStateDict[item.name];
                }
                else
                {
                    interactiveStateDict.Add(item.name, item.isDone);
                }
            }
            foreach (var item in FindObjectsOfType<MultipleInteractions>())
            {
                if (MultipleInteractionsDict.ContainsKey(item.name))
                {
                    item.isDone = MultipleInteractionsDict[item.name];
                }
                else
                {
                MultipleInteractionsDict.Add(item.name, item.isDone);
                }
            }
        }
    //here
    private void OnUpdateUIEvent(ItemDetails itemDetails, int arg2)
        {
            if (itemDetails != null)
            {
                itemAvailableDict[itemDetails.itemName] = false;
            }
        }

    public GameSaveData GenerateSaveData()
    {
        GameSaveData savedata = new GameSaveData();
        savedata.itemAvailableDict = itemAvailableDict;
        savedata.interactiveStateDict = interactiveStateDict;
        savedata.MultipleInteractionsDict = MultipleInteractionsDict;
        return savedata;
    }

    public void RestoreGameData(GameSaveData SaveData)
    {
        this.itemAvailableDict = SaveData.itemAvailableDict;
        this.interactiveStateDict = SaveData.interactiveStateDict;
        this.MultipleInteractionsDict = SaveData.MultipleInteractionsDict;
    }

    public void ResetToInitialState()
    {
        this.itemAvailableDict.Clear();
        this.interactiveStateDict.Clear();
        this.MultipleInteractionsDict.Clear();
    }
}
