using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetHotHydron : interactive
{
    public GameObject hotHydron;

    private BoxCollider2D coll;
    private void Awake()
    {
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
            // spriteRenderer.sprite = openSprite;
            transform.GetChild(0).gameObject.SetActive(true);//我觉得不错，加了这个，在一个方法大体不变的情况下能实现两种功能。
            coll.enabled = false;
        }
    }

    protected override void OnClickedAction()
    {
        hotHydron.transform.gameObject.SetActive(true);
        coll.enabled = false;
    }
}
