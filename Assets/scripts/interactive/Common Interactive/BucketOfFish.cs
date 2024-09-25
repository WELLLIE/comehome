using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BucketOfFish : interactive
{
    private SpriteRenderer spriteRenderer;

    private BoxCollider2D coll;

    public Sprite IsDoneSprite;

    public CharacterH31 characterH31;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        coll = GetComponent<BoxCollider2D>();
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
            spriteRenderer.sprite = IsDoneSprite;
            coll.enabled = false;
        }
    }

    public override void CheckItem(ItemName itemName)//
    {
        //使用物品，移除物品
        if (itemName == requireItem)
        {
            OnClickedAction();
            EventHandler.CallItemUseEvent(itemName);
            isDone = true;
            characterH31.isDone = true;
        }
    }

    protected override void OnClickedAction()
    {
        spriteRenderer.sprite = IsDoneSprite;
        coll.enabled = false;
    }
}
