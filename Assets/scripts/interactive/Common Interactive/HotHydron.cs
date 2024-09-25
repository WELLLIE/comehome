using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HotHydron : interactive
{
    public ItemName requireItem2;

    public ItemName requireItem3;

    public ItemName GetItemName;

    public ItemName GetItemName2;

    public override void CheckItem(ItemName itemName)//
    {
        if (itemName == requireItem)
        {
            //使用物品，移除物品

            OnClickedAction();

            EventHandler.CallItemUseEvent(itemName);
        }
        if (itemName == requireItem2)
        {
            //使用物品，移除物品

            OnClickedAction2();

            EventHandler.CallItemUseEvent(itemName);

        }
        if(itemName == requireItem3)
        {
            OnClickedAction3();
            EventHandler.CallItemUseEvent(itemName);
        }
    }

    protected override void OnClickedAction()
    {
        InventoryManager.Instance.AddItemName(GetItemName);
    }

    protected void OnClickedAction2()
    {
        //Debug.Log("1");
        InventoryManager.Instance.AddItemName(GetItemName2);
    }

    protected void OnClickedAction3()
    {
        //Debug.Log("1");
        InventoryManager.Instance.AddItemName(GetItemName);
    }
}
