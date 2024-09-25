using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class 娱乐室3 : interactive
{
    public interactive[] interactives;

    public SpriteRenderer[] spriteRenderers;

    public Sprite[] sprites;

    public ItemName[] itemNames;

    public GameObject GameObject;

    public ItemName GetItem;

    public BoxCollider2D boxCollider2D;
    private void Awake()
    {
        boxCollider2D = GetComponent<BoxCollider2D>();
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
        for (int i = 0; i < interactives.Length; i++)
        {
            if (interactives[i].isDone)
            {
                spriteRenderers[i].sprite = sprites[i];
            }
        }
    }

    public override void CheckItem(ItemName itemName)
    {
        if (!isDone)
        {
            OnClickedAction();
        }

        for (int i = 0; i < interactives.Length; i++)
        {
            if (!isDone && itemName == itemNames[i])
            {
                EventHandler.CallItemUseEvent(itemName);
                spriteRenderers[i].sprite = sprites[i];
                interactives[i].isDone = true;
            }
        }
    }

    protected override void OnClickedAction()
    {
        for (int i = 0; i < interactives.Length; i++)
        {
            if (!interactives[i].isDone)
            {
                return;
            }
        }
        boxCollider2D.enabled = false;
        gameObject.SetActive(true);
    }
}
