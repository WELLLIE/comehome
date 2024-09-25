using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class purse : interactive
{
    public ItemName itemName;
    public EventName eventName;
    public DialogueManager dialogueManager;
    public string[] dialogueSentences;
    public string[] names;
    public GameObject gameObjectappear;
    public GameObject gameObjectappear2;
    public GameObject gameObjectappear3;
    public GameObject gameObjectdisappear;
    protected override void OnClickedAction()
    {
        dialogueManager.StartDialogue(dialogueSentences,names);
        InventoryManager.Instance.AddItemName(itemName);
        EventHandler.CallPassEvent(eventName);
        this.gameObject.SetActive(false);
        gameObjectappear.SetActive(true);
        gameObjectappear2.SetActive(true);
        gameObjectappear3.SetActive(true);
        gameObjectdisappear.SetActive(false);
    }
}
