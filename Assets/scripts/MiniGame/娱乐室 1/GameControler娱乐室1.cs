using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControler娱乐室1 : interactive
{
    public SpriteRenderer spriteRenderer;

    public int index;

    private int fraction;

    public Sprite openSprite;

    private void Awake()
    {
        index = 0;
        fraction = 0;
    }

    private void OnEnable()
    {
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
        EventHandler.MiniGameCheck += OnMiniGameCheck;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
        EventHandler.MiniGameCheck -= OnMiniGameCheck;
    }

    private void OnMiniGameCheck(int number)
    {
        index++;
        fraction += number;
        if (index == 3 && fraction > 100)
        {
            spriteRenderer.sprite = openSprite;
            transform.GetChild(0).gameObject.SetActive(true);
            isDone = true;
        }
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
        }
    }
}
