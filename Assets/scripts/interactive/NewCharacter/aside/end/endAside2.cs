using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class endAside2 : Character
{
    public void aside2()
    {
        dialogueManager.StartDialogue(dialogueSentences, names);
    }
    
}
