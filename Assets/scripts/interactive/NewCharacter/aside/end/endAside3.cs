using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class endAside3 : Character
{
    private void Awake()
    {
        dialogueManager.StartDialogue(dialogueSentences, names);
    }
}
