using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class reception : Character
{
    protected override void OnClickedAction()
    {
        //这要写到前头，不然就用不了
        for (int i = 0; i < packages.Length; i++)
        {
            packages[i].isDone = true;
            packages[i].Action(ItemName.none);
            break;
        }
    }
}
