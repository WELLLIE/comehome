using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour, ISaveable
{
    private Dictionary<string,bool> miniGameStateDict = new Dictionary<string,bool>();
    private void OnEnable()
    {
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
        EventHandler.GamePassEvent += OnGamePassEvent;
        EventHandler.StartNewGameEvent += OnstarNewGameEvent;
        EventHandler.gamecontinue += Ongamecontinue;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
        EventHandler.GamePassEvent -= OnGamePassEvent;
        EventHandler.StartNewGameEvent += OnstarNewGameEvent;
        EventHandler.gamecontinue -= Ongamecontinue;
    }

    private void OnstarNewGameEvent()
    {
        EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
    }
    private void Ongamecontinue()
    {
        EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
    }

    void Start()
    {
        ISaveable saveable = this;
        EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
        saveable.SaveableRegister();
    }

    private void OnAfterSceneLoadedEvent()
    {
        foreach(var miniGame in FindObjectsOfType<MiniGame>())
        {
            string gameName = miniGame.gameName.ToString();
            if(miniGameStateDict.TryGetValue(gameName,out bool isFinish))
            {
                miniGame.isFinish = isFinish;
                miniGame.onUpdateGameState();
            }
        }
    }
    private void OnGamePassEvent(SceneName gameName)
    {
        miniGameStateDict[gameName.ToString()] = true;
    }
    GameSaveData ISaveable.GenerateSaveData()
    {
        GameSaveData saveData = new GameSaveData();
        saveData.miniGameStateDict = miniGameStateDict;
        return saveData;
    }

    void ISaveable.RestoreGameData(GameSaveData SaveData)
    {
        miniGameStateDict = SaveData.miniGameStateDict;
    }

    public void ResetToInitialState()
    {
        miniGameStateDict.Clear();
    }
}
