using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public DialogueManager dialogueManager;
    public package[] packages;
    public ItemName[] itemNames;
    public string[] dialogueSentences;
    public string[] names;
//    public bool isDone;

    private void Start()
    {
        for (int i = 0; i < packages.Length; i++)
        {
            if (packages[i].isDone == true)
            {
                packages[i].OnAfterEvent();
                return;
            }
        }
    }

    public virtual void CheckItem(ItemName itemName)
    {
        for (int i = 0; i < packages.Length; i++)
        {
            if (itemNames[i] == itemName)
            {
                packages[i].isDone = true;//这里储存的是状态
                packages[i].Action(itemName);
                return;
            }
        }

        EmptyClicked();
    }
    public void EmptyClicked()
    {
        dialogueManager.StartDialogue(dialogueSentences, names);
        OnClickedAction();//
        //要写一个方法去调用
    }
    protected virtual void OnClickedAction()//这里储存的是结果
    {
        
    }
}
