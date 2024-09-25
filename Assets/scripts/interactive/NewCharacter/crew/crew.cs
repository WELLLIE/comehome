using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class crew : Character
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
