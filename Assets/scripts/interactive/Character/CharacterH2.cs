using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class CharacterH2 : interactive
{
    private DialogueControler dialogueControler;

    private void Awake()
    {
        dialogueControler = GetComponent<DialogueControler>();
    }

    public override void EmptyClicked()
    {
        if (isDone)
        {
            dialogueControler.ShowDialogueFinish();
        }
        else
        {
            dialogueControler.ShowDialogueEmpty();
        }
            //对话内容B
    }

    protected override void OnClickedAction()
    {
        //对话内容A使用了正确的道具
        dialogueControler.ShowDialogueFinish();
    }
}
