using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Event : MonoBehaviour
{
    public UnityEvent OnEventFinish;

    public EventName eventName;

    public bool isFinish;

    public void onUpdateEventState()
    {
        if (isFinish)
        {
            OnEventFinish?.Invoke();
        }
    }
}
