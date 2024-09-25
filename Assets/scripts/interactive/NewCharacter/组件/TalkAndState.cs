using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkAndState : package//状态改变的意思
{
    //说话并且交换物品
    public GameObject disappearObject;
    public GameObject appearObject;
    public DialogueManager dialogueManager;
    public string[] dialogueSentences;
    public string[] names;

    public override void OnAfterEvent()//
    {
        appearObject.SetActive(true);
        disappearObject.SetActive(false);
    }
    public override void Action(ItemName itemName)
    {
        if (IsConsumableItems)
        {
            dialogueManager.StartDialogue(dialogueSentences,names);
            EventHandler.ItemUseEvent(itemName);
            appearObject.SetActive(true);
            disappearObject.SetActive(false);
        }
        else
        {
            dialogueManager.StartDialogue(dialogueSentences,names);
            appearObject.SetActive(true);
            disappearObject.SetActive(false);
        }
    }
}
