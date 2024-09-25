using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character超市 : interactive
{
    private DialogueControler dialogueControler;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    public BoxCollider2D boxCollider1;
    public Sprite sprite;
    public GameObject phone;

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
            phone.SetActive(false);
        }
        else
        {
            boxCollider = boxCollider1;
            spriteRenderer.sprite = sprite;
            phone.SetActive(true);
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
        gameObject.SetActive(true);
        dialogueControler.ShowDialogueFinish();
    }
}
