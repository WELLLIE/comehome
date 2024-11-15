using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EventManager : MonoBehaviour, ISaveable
{
    private Dictionary<EventName, bool> EventStateDict = new Dictionary<EventName, bool>();
    private EventName nowEvent;
    private bool getphone;
    public GameObject Button;
    public Button openButton;

    private void Start()
    {
        ISaveable saveable = this;
        saveable.SaveableRegister();
        if(getphone)
        {
            Button.SetActive(true);
        }
    }

    private void OnEnable()
    {
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
        EventHandler.PassEvent += OnPassEvent;
        EventHandler.GetPhone += OnGetPhone;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
        EventHandler.PassEvent -= OnPassEvent;
        EventHandler.GetPhone -= OnGetPhone;
    }

    private void OnGetPhone()
    {
        Button.SetActive(true);
        getphone = true;
    }

    private void OnAfterSceneLoadedEvent()
    {
        foreach (var evt in FindObjectsOfType<Event>())//由对象的创建顺序决定顺序
        {
            if (EventStateDict.TryGetValue(evt.eventName, out bool isFinish))
            {
                evt.isFinish = isFinish;
                evt.onUpdateEventState();
            }
        }
    }
    private void OnPassEvent(EventName eventName)
    {
        nowEvent = eventName;
        EventStateDict[eventName] = true;
    }
    public GameSaveData GenerateSaveData()
    {
        GameSaveData saveData = new GameSaveData();
        saveData.EventStateDict = EventStateDict;
        saveData.nowEvent = nowEvent;
        saveData.getphone = getphone;
        return saveData;
    }
    public void RestoreGameData(GameSaveData SaveData)
    {
        EventStateDict = SaveData.EventStateDict;
        nowEvent = SaveData.nowEvent;
        getphone = SaveData.getphone;
    }

    public void ResetToInitialState()
    {
        EventStateDict.Clear();
        getphone = false;
        Button.SetActive(false);
    }
}
