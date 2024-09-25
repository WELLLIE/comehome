using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//[RequireComponent(typeof(CharacterController))]

public class CharacterH31 : interactive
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
        //¶Ô»°ÄÚÈÝB
    }

    protected override void OnClickedAction()
    {

        dialogueControler.ShowDialogueFinish();
    }
}
