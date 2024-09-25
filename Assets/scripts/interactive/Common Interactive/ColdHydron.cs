using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdHydron : interactive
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
          
            EventHandler.CallItemUseEvent(itemName);

            OnClickedAction();
        }
        if (itemName == requireItem2)
        {
            //使用物品，移除物品

            EventHandler.CallItemUseEvent(itemName);

            OnClickedAction2();

        }
        if(itemName == requireItem3)
        {
            EventHandler.CallItemUseEvent(itemName);

            OnClickedAction3();
        }

    }

    protected override void OnClickedAction()
    {
        InventoryManager.Instance.AddItemName(GetItemName);
    }

    protected void OnClickedAction2()
    {
        InventoryManager.Instance.AddItemName(GetItemName2);
    }

    protected void OnClickedAction3()
    {
        InventoryManager.Instance.AddItemName(GetItemName);
    }
}

