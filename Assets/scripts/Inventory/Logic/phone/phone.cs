using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class phone : interactive //phone不是一种Item
{
    private SpriteRenderer thisspriteRenderer;
    private BoxCollider2D mycollider2D;
    public SpriteRenderer spriteRenderer;
    public GameObject aside;
    public Sprite image1; // 第一张图片
    public Sprite image2; // 第二张图片
    public float blinkDuration = 0.5f; // 闪烁的间隔时间 

    private void OnEnable()
    {
        EventHandler.jiantouxiaoshi += Calljiantouxiaoshi;
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
        StartCoroutine(Blink());
    }

    private void OnDisable()
    {
        EventHandler.jiantouxiaoshi -= Calljiantouxiaoshi;
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
        StopCoroutine(Blink());
    }

    private void OnAfterSceneLoadedEvent()
    {
        if(isDone)
        {
           this.gameObject.SetActive(false);
        }
    }

    private void Calljiantouxiaoshi()
    {
        spriteRenderer.enabled = false;
    }

    private void Start()
    {
        thisspriteRenderer = GetComponent<SpriteRenderer>();
        mycollider2D = GetComponent<BoxCollider2D>();
    }
    protected override void OnClickedAction()
    {
        thisspriteRenderer.enabled = false;
        mycollider2D.enabled = false;
        spriteRenderer.enabled = false;
        StopCoroutine(Blink());
        EventHandler.CallGetPhone();
        aside.SetActive(true);
    }

    private IEnumerator Blink()
    {
        spriteRenderer.enabled = true;
        while (true) 
        {
            spriteRenderer.sprite = image1;  // 切换到第一张图片
            yield return new WaitForSeconds(blinkDuration);

            spriteRenderer.sprite = image2;  // 切换到第二张图片
            yield return new WaitForSeconds(blinkDuration);
        }
    }
}
