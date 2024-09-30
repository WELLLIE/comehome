using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class gambling : interactive
{
    public UnityEvent OnFinish;
    public EventName eventName;
    public SceneName gameName;

    private SpriteRenderer spriteRenderer;

    private BoxCollider2D coll;

    public Sprite openSprite;

    public bool isEnd;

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
            if (!isEnd)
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

        if (!isEnd)
            transform.GetChild(0).gameObject.SetActive(true);
            coll.enabled = false;

        if (isEnd)
        {
            //string gamename  = gameName.ToString();
            EventHandler.CallGamePassEvent(gameName);
            EventHandler.CallPassEvent(eventName);
            OnFinish?.Invoke();
        }
    }
}
