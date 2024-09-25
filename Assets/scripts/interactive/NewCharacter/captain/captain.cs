using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class captain : Character
{
    public EventName eventName;
    //广播并且接待大厅发生变化
    protected override void OnClickedAction()
    {
        EventHandler.CallPassEvent(eventName);//这要写到前头，不然就用不了
        for (int i = 0; i < packages.Length; i++)
        {
            packages[i].isDone = true;
            packages[i].Action(ItemName.none);
                break;
        }
    }
}
