using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class oldman : Character
{
    public interactive interactive1;
    public interactive interactive2;
    public string[] dialogueSentences2;

    protected override void OnClickedAction()
    {
        if(interactive1.isDone && interactive2.isDone)
        {
            for (int i = 0; i < packages.Length; i++)
            {
                    packages[i].isDone = true;//这里储存的是状态
                    packages[i].Action(ItemName.none);
            }
            dialogueManager.StartDialogue(dialogueSentences2, names);
        }
    }
}
