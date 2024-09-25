using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class littleboy : Character
{
    public GameObject gameObjectappear;
    public EventName eventName;   
    protected override void OnClickedAction()
    {
        EventHandler.CallPassEvent(eventName);
        for (int i = 0; i < packages.Length; i++)
        {
            packages[i].isDone = true;
            packages[i].Action(ItemName.none);
            break;
        }

        gameObjectappear.SetActive(true);
    }
}
