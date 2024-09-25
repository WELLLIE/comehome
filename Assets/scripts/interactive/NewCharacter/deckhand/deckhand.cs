using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deckhand : Character
{
    public EventName eventName;
    protected override void OnClickedAction()
    {
        EventHandler.CallPassEvent(eventName);
    }
}
