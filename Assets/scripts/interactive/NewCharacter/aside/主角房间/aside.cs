using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aside : Character
{
    public EventName eventName;
    private void Start()
    {
        dialogueManager.StartDialogue(dialogueSentences, names);
        EventHandler.CallPassEvent(eventName);
    }
}
