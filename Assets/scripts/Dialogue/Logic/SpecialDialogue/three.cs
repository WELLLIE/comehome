using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class three : DialogueManager
{
    public UnityEvent OnEventFinish;
    public EventName eventName;
    public override void OnEndAction()
    {
        EventHandler.CallPassEvent(eventName);
        OnEventFinish?.Invoke();    
    }
}
