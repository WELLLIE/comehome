//using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using static UnityEditor.Profiling.RawFrameDataView;

public class InventoryManager : Singleton<InventoryManager>, ISaveable
{
    private int startItem;
    private bool getphone;
    private bool getmoney;
    public ItemDataList_SO itemData;
    [SerializeField] List<ItemName> itemList = new List<ItemName>();

    private void Start()
    {
        ISaveable saveable = this;
        saveable.SaveableRegister();
        OnAfterSceneLoadedEvent();
    }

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

            for (int i = 0; i < 5; i++)//把0改为了startItem ,把itemList.Count改为了startItem+4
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
            startItem = Mathf.Max(itemList.Count - 5, 0);//背包系统 要注意startitem和UI

            // 更新 UI
            for (int i = 0; i < 5; i++)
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
        CheckPhoneMoney(itemName);
        if (!itemList.Contains(itemName))
        {
            itemList.Add(itemName);
            if(itemList.Count - startItem -1 < 5 && itemList.Count - startItem - 1 != -1)//
            {
                EventHandler.CallUpdateUIEvent(itemData.GetItemDetails(itemName), itemList.Count - startItem -1);//把它弄进来了
            }else
            {
                startItem = itemList.Count - 5;
                for (int i = 0;i < 5; i++)
                {
                    EventHandler.CallUpdateUIEvent(itemData.GetItemDetails(itemList[itemList.Count -5 + i]), i);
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

        if(itemList.Count - startItem < 5) 
        {
            startItem -= amount;
        }

        for (int i = 0; i < 5; i++)// 把0改为了startItem，把itemList.Count改为了starItem+3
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

    public void CheckPhoneMoney(ItemName itemName)
    {
        if(itemName == ItemName.phone)
        {
            getphone = true;
        }
        if(itemName == ItemName.money)
        {
            getmoney = true;
        }
        if(getphone && getmoney)
        {
            Debug.Log("end");
            EventHandler.CallPassEvent(EventName.end);
        }
    }


    public GameSaveData GenerateSaveData()
    {
        GameSaveData saveData = new GameSaveData();
        saveData.startItem = this.startItem;
        saveData.itemList = this.itemList;
        return saveData;
    }

    public void RestoreGameData(GameSaveData SaveData)
    {
        this.startItem = SaveData.startItem;
        this.itemList = SaveData.itemList;
    }

    public void ResetToInitialState()
    {
        this.startItem = 0;
        itemList.Clear();
        for (int i = 0; i < 5; i++)
        {
        
                EventHandler.CallUpdateUIEvent(null, i);
        }
    }
}
