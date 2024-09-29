using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSaveData : MonoBehaviour
{
    public SceneName StartScene;
    public Dictionary<string, bool> miniGameStateDict = new Dictionary<string, bool>();
    public Dictionary<EventName, bool> EventStateDict = new Dictionary<EventName, bool>();
    public EventName nowEvent;
    public int startItem;
    public List<ItemName> itemList = new List<ItemName>();
    public Dictionary<ItemName, bool> itemAvailableDict = new Dictionary<ItemName, bool>();
    public Dictionary<string, bool> interactiveStateDict = new Dictionary<string, bool>();
    public Dictionary<string, bool> MultipleInteractionsDict = new Dictionary<string, bool>();
}
