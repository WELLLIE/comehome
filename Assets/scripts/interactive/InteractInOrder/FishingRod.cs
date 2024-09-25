using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingRod : interactive
{
    // Start is called before the first frame update
    private SpriteRenderer spriteRenderer;

    private BoxCollider2D coll;

    public Sprite openSprite;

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
            transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            spriteRenderer.sprite = openSprite;
            coll.enabled = false;
        }
    }
    protected override void OnClickedAction()
    {
        spriteRenderer.sprite = openSprite;

        transform.GetChild(0).gameObject.SetActive(true);
        coll.enabled = false;
    }
}
