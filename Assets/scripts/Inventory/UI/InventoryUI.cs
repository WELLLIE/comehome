using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    
    public SlotUI[] slotUI;
    private void OnEnable()
    {
         EventHandler.UpdateUIEvent += OnUpdateUIEvent;
        EventHandler.ItemSelectedEvent += OnItemSelectedEvent;
    }

    private void OnDisable()
    {
        EventHandler.UpdateUIEvent -= OnUpdateUIEvent;
        EventHandler.ItemSelectedEvent -= OnItemSelectedEvent;
    }

    //是不是可以使用一个循环，如果他是none，则可以开始更新
    private void OnUpdateUIEvent(ItemDetails itemDetails,int index)
    {
            if (index != -1)
            slotUI[index].OnChangeItem();
            if (itemDetails == null)//找到了
            {   if(index != -1)
                slotUI[index].SetEmpty();//
        }
            else
            {

            // currentIndex = index;
            if (index != -1)
            slotUI[index].SetItem(itemDetails);//
            }
    }
    private void OnItemSelectedEvent(ItemDetails cuItem, bool isSelected)
    {
        for(int i = 0; i < slotUI.Length; i++)
        {
            if(slotUI[i].currentItem != cuItem)
            {
                slotUI[i].OnClickedOther();
            }
        }
    }
}