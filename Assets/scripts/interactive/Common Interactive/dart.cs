using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dart : interactive
{
    private SpriteRenderer spriteRenderer;

    public ItemName requireItem1;
    public ItemName requireItem2;

    private Collider2D coll;
    public int number;

    public Sprite openSprite;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        coll = GetComponent<Collider2D>();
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
            //spriteRenderer.sprite = openSprite;
            transform.GetChild(0).gameObject.SetActive(true);
            coll.enabled = false;
        }
    }
    public override void CheckItem(ItemName itemName)
    {
        if (itemName == requireItem)
        {
            OnClickedAction();
            isDone = true;
            EventHandler.CallItemUseEvent(itemName);
            EventHandler.CallMiniGameCheck(number,this);
        }

        if (itemName == requireItem1)
        {
            OnClickedAction();
            isDone = true;
            EventHandler.CallItemUseEvent(itemName);
            EventHandler.CallMiniGameCheck(number,this);
        }

        if (itemName == requireItem2)
        {
            OnClickedAction();
            isDone = true;
            EventHandler.CallItemUseEvent(itemName);
            EventHandler.CallMiniGameCheck(number,this);
        }
    }
    protected override void OnClickedAction()
    {
        //spriteRenderer.sprite = openSprite;

        transform.GetChild(0).gameObject.SetActive(true);
        coll.enabled = false;
    }
}
