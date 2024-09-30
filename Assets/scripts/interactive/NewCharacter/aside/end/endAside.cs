using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class endAside : Character
{
    private void OnEnable()
    {
        EventHandler.PassEvent += OnCallPassEvent;    
    }
    private void OnDisable()
    {
        EventHandler.PassEvent -= OnCallPassEvent;
    }

    private void OnCallPassEvent(EventName name)
    {
        if(name == EventName.end)
        {
            dialogueManager.StartDialogue(dialogueSentences, names);
        }
    }
}
