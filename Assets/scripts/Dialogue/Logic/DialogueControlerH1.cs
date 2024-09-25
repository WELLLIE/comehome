using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueControlerH1 : DialogueControler
{
    public bool isFirst = true;

    public bool isWrong1;

    public bool isWrong2;

    public DialogueData_SO dialogueWrong1;
    public DialogueData_SO dialogueWrong2;
    public DialogueData_SO dialogueF1;
    public DialogueData_SO dialogueF2;
    public DialogueData_SO dialogueF3;
    public DialogueData_SO dialogueF4;

    public Stack<string> dialogueWrong1Stack;
    public Stack<string> dialogueWrong2Stack;
    public Stack<string> dialogueF1Stack;
    public Stack<string> dialogueF2Stack;
    public Stack<string> dialogueF3Stack;
    public Stack<string> dialogueF4Stack;

    public override void FillDialogueStack()
    {
        dialogueEmptyStack = new Stack<string>();
        dialogueFinishStack = new Stack<string>();
        dialogueWrong1Stack = new Stack<string>();
        dialogueWrong2Stack = new Stack<string>();
        dialogueF1Stack = new Stack<string>();
        dialogueF2Stack = new Stack<string>();
        dialogueF3Stack = new Stack<string>();
        dialogueF4Stack = new Stack<string>();


        for (int i = dialogueEmpty.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueEmptyStack.Push(dialogueEmpty.dialogueList[i]);
        }
        for (int i = dialogueFinish.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueFinishStack.Push(dialogueFinish.dialogueList[i]);
        }
        for (int i = dialogueWrong1.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueWrong1Stack.Push(dialogueWrong1.dialogueList[i]);
        }
        for (int i = dialogueWrong2.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueWrong2Stack.Push(dialogueWrong2.dialogueList[i]);
        }
        for (int i = dialogueF1.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueF1Stack.Push(dialogueF1.dialogueList[i]);
        }
        for (int i = dialogueF2.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueF2Stack.Push(dialogueF2.dialogueList[i]);
        }
        for (int i = dialogueF3.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueF3Stack.Push(dialogueF3.dialogueList[i]);
        }
        for (int i = dialogueF4.dialogueList.Count - 1; i > -1; i--)
        {
            dialogueF4Stack.Push(dialogueF4.dialogueList[i]);
        }
    }

    public void ShowDialogueWrong1()
    {   
        isWrong1 = true;
        if (!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueWrong1Stack));
        }
    }

    public void ShowDialogueWrong2()
    {
        isWrong2 = true;
        if (!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueWrong2Stack));
        }
    }
    public void ShowDialogueF1()
    {
        if (!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueF1Stack));
        }
    }
    public void ShowDialogueF2()
    {
        if (!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueF2Stack));
        }
    }
    public void ShowDialogueF3()
    {
        if (!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueF3Stack));
        }
    }
    public void ShowDialogueF4()
    {
        if (!isTalking)
        {
            StartCoroutine(DialogueRoutine(dialogueF4Stack));
        }
    }

    protected override IEnumerator DialogueRoutine(Stack<string> data)
    {
        isTalking = true;

        if (data.TryPop(out string result))
        {
            EventHandler.CallShowDialogueEvent(result);
            yield return null;
            isTalking = false;
            EventHandler.CallGameStateChangeEvent(GameState.Pause);
        }
        else
        {
            EventHandler.CallShowDialogueEvent(string.Empty);
            FillDialogueStack();
            isWrong1 = false;//
            isWrong2 = false;//
            isFirst = false;//
            isTalking = false;
            EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
        }
    }
}


