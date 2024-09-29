using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character控制室 : interactive
{
    public DialogueControler dialogueControler;
    public SceneName gameName;
    public SpriteRenderer spriteRenderer;
    public ItemName wrongItemName;
    public Sprite sprite;
    private void Awake()
    {
        dialogueControler = GetComponent<DialogueControler>();
        spriteRenderer = GetComponent<SpriteRenderer>();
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
            spriteRenderer.sprite = sprite;   
        }
    }
    public override void CheckItem(ItemName itemName)
    {
        if (itemName == requireItem)
        {
            //使用物品，移除物品

            OnClickedAction();

            isDone = true;
            EventHandler.CallItemUseEvent(itemName);
        }
        else if(itemName == wrongItemName)
        {
            EventHandler.CallItemUseEvent(itemName);
        }
        else
        {
        }

    }
    protected override void OnClickedAction()
    {
        spriteRenderer.sprite = sprite;
        dialogueControler.ShowDialogueFinish();
        //string gamename = gameName.ToString();
        EventHandler.CallGamePassEvent(gameName);
    }
    public override void EmptyClicked()
    {
        if(isDone)
        {
            dialogueControler.ShowDialogueFinish();
        }
        else
        {
            dialogueControler.ShowDialogueEmpty();
        }
    }
}
