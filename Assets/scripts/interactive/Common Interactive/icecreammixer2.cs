using System.Collections;
using System.Collections.Generic;
//using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class icecreammixer2 : interactive
{
    public ItemName GetItem;
    public interactive[] interactives;

    public override void CheckItem(ItemName itemName)
    {
        if (itemName == requireItem && !isDone && requireItem != ItemName.none)
        {

            //使用物品，移除物品
            OnClickedAction();

            isDone = true;

        }
    }
    protected override void OnClickedAction()
    {
        for(int i = 0; i < interactives.Length; i++)
        {
            if (!interactives[i].isDone)
            {
                return;
            }
        }
        EventHandler.CallItemUseEvent(requireItem);
        InventoryManager.Instance.AddItemName(GetItem);
    }
}
