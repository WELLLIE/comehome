using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class reception2 : Character
{
    public GameObject gameObject1;
    public EventName eventName;
    protected override void OnClickedAction()
    {
        gameObject1.SetActive(true);
        EventHandler.CallPassEvent(eventName);
    }
}
