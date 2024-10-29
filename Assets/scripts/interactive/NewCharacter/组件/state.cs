using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class state : package
{
    //改变角色状态
    public GameObject disappearObject;
    public GameObject appearObject;
/*    private void OnEnable()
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
            appearObject.SetActive(true);
            disappearObject.SetActive(false);
        }
    }
*/
    public override void OnAfterEvent()//这是专门属于state的
    {
        appearObject.SetActive(true);
        disappearObject.SetActive(false);
        EventHandler.CallAfterSceneLoadedEvent();//再更新一遍
    }
    public override void Action(ItemName itemName)
    {
        if (IsConsumableItems)
        {
            appearObject.SetActive(true);
            EventHandler.ItemUseEvent(itemName);
            disappearObject.SetActive(false);
        }
        else
        {
            appearObject.SetActive(true);
            disappearObject.SetActive(false);
        }
    }
}
