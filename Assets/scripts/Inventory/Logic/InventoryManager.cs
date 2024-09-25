using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : Singleton<InventoryManager>
{
    public ItemDataList_SO itemData;
    
    [SerializeField] List<ItemName> itemList = new List<ItemName>();

    public int startItem;

    private void OnEnable()
    {
        //注册处理程序
        EventHandler.ItemUseEvent += OnItemUseEvent;
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
    }

    private void OnDisable()
    {
        EventHandler.ItemUseEvent -= OnItemUseEvent;
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
    }

    private void OnAfterSceneLoadedEvent()
    {
        if(itemList.Count == 0)
        {
            EventHandler.CallUpdateUIEvent(null, -1);
        }
        else
        {

            for (int i = 0; i < 4; i++)//把0改为了startItem ,把itemList.Count改为了startItem+4
            {   
                if(itemList.Count > startItem + i)
                EventHandler.CallUpdateUIEvent(itemData.GetItemDetails(itemList[startItem + i]),i);
            }
        }
    }
    //引发ItemUseEvent事件
    private void OnItemUseEvent(ItemName itemName)
    {
 
        var index = GetItemIndex(itemName);

        if (index != -1)
        {
            itemList.RemoveAt(index);

            // 重新计算 startItem 的值
            startItem = Mathf.Max(itemList.Count - 4, 0);//背包系统 要注意startitem和UI

            // 更新 UI
            for (int i = 0; i < 4; i++)
            {
                if (startItem + i < itemList.Count)
                {
                    EventHandler.CallUpdateUIEvent(itemData.GetItemDetails(itemList[startItem + i]), i);
                }
                else
                {
                    EventHandler.CallUpdateUIEvent(null, i);
                }
            }
        }
    }

    public void AddItemName(ItemName itemName)
    {
        
        if (!itemList.Contains(itemName))
        {
            itemList.Add(itemName);
            if(itemList.Count - startItem -1 < 4 && itemList.Count - startItem - 1 != -1)//
            {
                EventHandler.CallUpdateUIEvent(itemData.GetItemDetails(itemName), itemList.Count - startItem -1);//把它弄进来了
            }else
            {
                startItem = itemList.Count - 4;
                for (int i = 0;i < 4; i++)
                {
                    EventHandler.CallUpdateUIEvent(itemData.GetItemDetails(itemList[itemList.Count -4 + i]), i);
                }
                
            }
        }
    }

    public void SwitchItem(int amount)//
    {
        startItem += amount;
        if(startItem <0)
        {
            startItem = 0;
            return;
        }

        if(itemList.Count - startItem < 4) 
        {
            startItem -= amount;
        }

        for (int i = 0; i < 4; i++)// 把0改为了startItem，把itemList.Count改为了starItem+3
        {
            if (itemList.Count > startItem + i)
            EventHandler.CallUpdateUIEvent(itemData.GetItemDetails(itemList[startItem + i]), i);
        }
    }

    private int GetItemIndex(ItemName itemName)
    {
        for(int i = 0;i < itemList.Count;i++)
        {
            if (itemList[i] == itemName)
            {
                return i;
            }       
        }
        return - 1;
    }

    public int GetListCount()
    {
        return itemList.Count;
    }
}
