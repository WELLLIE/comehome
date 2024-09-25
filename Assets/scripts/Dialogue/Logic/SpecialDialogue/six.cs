using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class six : DialogueManager
{
    public GameObject gameObject1;
    public EventName eventName;
    public override void OnstartAction()
    {
        //        startgameObjectfalse.SetActive(false);
        gameObject1.SetActive(true);
        EventHandler.CallPassEvent(eventName);
    }
}
