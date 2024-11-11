using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class stateAndappear : package
{
    //改变角色状态
    public GameObject disappearObject;
    public GameObject appearObject;
    public override void OnAfterEvent()//这是专门属于state的
    {
        appearObject.SetActive(true);
        disappearObject.SetActive(false);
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
