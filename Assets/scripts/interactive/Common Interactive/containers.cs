using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class containers : interactive
{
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
            Transform parentTransform = transform;

            // 遍历所有子物体
            foreach (Transform child in parentTransform)
            {
                // 激活每一个子物体
                child.gameObject.SetActive(false);
            }
        }
        else
        {
            spriteRenderer.sprite = openSprite;
            Transform parentTransform = transform;

            // 遍历所有子物体
            foreach (Transform child in parentTransform)
            {
                // 激活每一个子物体
                child.gameObject.SetActive(true);
            }

            coll.enabled = false;
        }
    }
    protected override void OnClickedAction()
    {
        spriteRenderer.sprite = openSprite;

        Transform parentTransform = transform;

        // 遍历所有子物体
        foreach (Transform child in parentTransform)
        {
            // 激活每一个子物体
            child.gameObject.SetActive(true);
        }

        coll.enabled = false;
    }
}
