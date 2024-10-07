using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class eight : DialogueManager
{
    public UnityEvent failEvent;
    public override void OnEndAction()
    {
        failEvent?.Invoke();
    }
}
