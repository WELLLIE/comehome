using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character小男孩 : interactive
{
    private DialogueControler dialogueControler;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    public Sprite sprite;
    public SceneName gameName;

    private void Awake()
    {
        dialogueControler = GetComponent<DialogueControler>();
        boxCollider = GetComponent<BoxCollider2D>();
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
            gameObject.SetActive(true);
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
        spriteRenderer.sprite = sprite;
        dialogueControler.ShowDialogueFinish();
        //string gamename = gameName.ToString();
        EventHandler.CallGamePassEvent(gameName);
    }
}
