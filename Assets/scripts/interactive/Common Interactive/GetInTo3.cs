using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetInTo3 : interactive
{
    public int index;
    private void Awake()
    {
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
            transform.GetChild(index).gameObject.SetActive(false);
        }
        else
        {
            // spriteRenderer.sprite = openSprite;
            transform.GetChild(index).gameObject.SetActive(true);
        }
    }

    //    public override void CheckItem(ItemName itemName)//
    //    {
    //使用物品，移除物品
    //        if(!isDone)
    //          OnClickedAction();
    //          isDone = true;
    //    }

    protected override void OnClickedAction()
    {
        //spriteRenderer.sprite = openSprite;
        transform.GetChild(index).gameObject.SetActive(true);
    }
}
