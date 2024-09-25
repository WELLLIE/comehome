using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character老奶奶 : interactive
{
    private DialogueControler dialogueControler;
    private void Awake()
    {
        dialogueControler = GetComponent<DialogueControler>();
    }
    private void OnEnable()
    {
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
    }
    private void OnAfterSceneLoadedEvent()
    {
        if (!isDone)
        {
            
        }
        else
        {
            gameObject.SetActive(false);
        }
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
        //对话内容A使用了正确的道具b
        dialogueControler.ShowDialogueFinish();
    }
}
