using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Character控制室前 : interactive
{
    public DialogueControler dialogueControler;

    public SpriteRenderer spriteRenderer;

    public BoxCollider2D mycollider;

    public Sprite sprite;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mycollider = GetComponent<BoxCollider2D>();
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

                transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            spriteRenderer.sprite = sprite;
            transform.GetChild(0).gameObject.SetActive(true);
            mycollider.enabled = false;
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

    }
    protected override void OnClickedAction()
    {
        spriteRenderer.sprite = sprite;
        transform.GetChild(0).gameObject.SetActive(true);
        mycollider.enabled = false;
    }
    public override void EmptyClicked()
    {
        dialogueControler.ShowDialogueEmpty();
    }
}
