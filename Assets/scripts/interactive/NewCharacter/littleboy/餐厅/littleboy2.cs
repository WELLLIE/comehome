using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class littleboy2 : Character
{
    protected override void OnClickedAction()
    { 
        for (int i = 0; i < packages.Length; i++)
        {
            packages[i].isDone = true;
            packages[i].Action(ItemName.none);
            break;
        }
    }
}
