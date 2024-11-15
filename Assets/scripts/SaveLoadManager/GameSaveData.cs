using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSaveData
{
    public SceneName currentScene;
    public Dictionary<string, bool> miniGameStateDict;
    public Dictionary<EventName, bool> EventStateDict;
    public EventName nowEvent;
    public int startItem;
    public List<ItemName> itemList = new List<ItemName>();
    public Dictionary<ItemName, bool> itemAvailableDict;
    public Dictionary<string, bool> interactiveStateDict;
    public Dictionary<string, bool> MultipleInteractionsDict;
    public bool getphone;
}
