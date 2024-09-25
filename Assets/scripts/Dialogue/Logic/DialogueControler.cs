using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueControler : MonoBehaviour
{
    public DialogueData_SO dialogueEmpty;
   public DialogueData_SO dialogueMid;
    public DialogueData_SO dialogueFinish;

    public Stack<string> dialogueEmptyStack;
    public Stack<string> dialogueMidStack;
    public Stack<string> dialogueFinishStack;

    protected bool isTalking;

    private void Awake()
    {
        FillDialogueStack();
    }
    public virtual void FillDialogueStack()
    {
        dialogueEmptyStack = new Stack<string>();
        dialogueMidStack = new Stack<string>();
        dialogueFinishStack = new Stack<string>();

        for (int i = dialogueEmpty.dialogueList.Count - 1; i > -1;i--)
        {
            dialogueEmptyStack.Push(dialogueEmpty.dialogueList[i]);
        }
        for (int i = dialogueMid.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueMidStack.Push(dialogueMid.dialogueList[i]);
        }
        for (int i = dialogueFinish.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueFinishStack.Push(dialogueFinish.dialogueList[i]);
        }

    }

    public void ShowDialogueEmpty()
    {
        if(!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueEmptyStack));
        }
    }
    public void ShowDialogueMid()
    {
        if (!isTalking)
       {
            StartCoroutine(DialogueRoutine(dialogueMidStack));
        }
    }
    public void ShowDialogueFinish()
    {
        if (!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueFinishStack));
        }
    }
    protected virtual IEnumerator DialogueRoutine(Stack<string> data)
    {
        isTalking = true;
        
        if (data.TryPop(out string result))
        {
            EventHandler.CallShowDialogueEvent(result);
            yield return null;
            isTalking=false;
            EventHandler.CallGameStateChangeEvent(GameState.Pause);
        }
        else
        {
            EventHandler.CallShowDialogueEvent(string.Empty);
            FillDialogueStack();
            isTalking = false;
            EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
        }
    }
}
