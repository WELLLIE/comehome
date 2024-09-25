using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class one : DialogueManager
{
    public oldwoman oldwoman;
    public littleboyrun littleboyrun1;
    public override void OnEndAction()
    {
        littleboyrun1.Forward();
        oldwoman.Forward();
    }
}
