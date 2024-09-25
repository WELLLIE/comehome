using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character娱乐室 : interactive
{
    private DialogueControler dialogueControler;
    public interactive[] interactives;
    public MiniGame miniGame;
    private void Awake()
    {
        dialogueControler = GetComponent<DialogueControler>();
    }

    public override void EmptyClicked()
    {
        if(!miniGame.isFinish)
        {
            CheckItem();
            if (!isDone)
            {
                dialogueControler.ShowDialogueEmpty();
            }
            else
            {
                dialogueControler.ShowDialogueMid();
            }
        }
        else
        {
            dialogueControler.ShowDialogueFinish();
        }
    }

    public void CheckItem()
    {
        for(int i = 0; i < interactives.Length; i++)
        {
            if (!interactives[i].isDone) 
            {
                return;
            }
        }
        isDone = true;
    }
}
