using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkAndExchange : package
{
    //说话并且交换物品
    public ItemName getItem;
    public DialogueManager dialogueManager;
    public string[] dialogueSentences;
    public string[] names;
    public override void Action(ItemName itemName)
    {
        if (IsConsumableItems)
        {
            dialogueManager.StartDialogue(dialogueSentences,names);
            EventHandler.ItemUseEvent(itemName);
            InventoryManager.Instance.AddItemName(getItem);
        }
        else
        {
            dialogueManager.StartDialogue(dialogueSentences,names);
            InventoryManager.Instance.AddItemName(getItem);
        }
    }
}
