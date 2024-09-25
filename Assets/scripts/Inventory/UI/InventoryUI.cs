using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
//    public Button leftButton, rightButton;
    
    public SlotUI[] slotUI;

//    public int currentIndex;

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
            // currentIndex = -1;
            // leftButton.interactable = false;
            // rightButton.interactable = false;
        }
            else
            {

            // currentIndex = index;
            if (index != -1)
            slotUI[index].SetItem(itemDetails);//

                /*            
                            if (index > 0)
                            {
                                leftButton.interactable = true;//
                            }
                            if (index == -1)
                            {
                                leftButton.interactable = false;
                                rightButton.interactable = false;
                            }
                */
            }
       


    }
    private void OnItemSelectedEvent(ItemDetails currentItem, bool isSelected)
    {
        for(int i = 0; i < slotUI.Length; i++)
        {
            slotUI[i].Onclick.SetActive(true);
        }
    }


    /*左右按钮事件*/

    /*   public void SwitchItem(int amount)
       {
           slotUI.OnChangeItem();//

           var index = currentIndex + amount;

           var total = InventoryManager.Instance.GetListCount();

           if (index <= 0)
           {
               leftButton.interactable = false;
               if (total <= 1)
               {
                   rightButton.interactable = false;
               }
               else
               {
                   rightButton.interactable = true;
               }

           }
           else if (index >= total - 1)
           {
               leftButton.interactable = true;
               rightButton.interactable = false;
           }
           else
           {
               leftButton.interactable = true;
               rightButton.interactable = true;
           }

           EventHandler.CallChangeItemEvent(index);
       }
    */



}