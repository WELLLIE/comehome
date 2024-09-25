using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Talk : package
{
    //说话并且交换物品
    public DialogueManager dialogueManager;
    public string[] dialogueSentences;
    public string[] names;
    public override void Action(ItemName itemName)
    {
        if (IsConsumableItems)
        {
            dialogueManager.StartDialogue(dialogueSentences,names);
            EventHandler.ItemUseEvent(itemName);
        }
        else
        {
            dialogueManager.StartDialogue(dialogueSentences,names);
        }
    }
}
