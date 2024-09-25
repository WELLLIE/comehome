using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultipleInteractions : MonoBehaviour
{
    public interactive[] interactives;
    public ItemName[] itemNames;
    public bool FinalNeedItem;
    public ItemName FinalNeed;
    public bool isDone;
    private bool isFinal;
    //不需要与物品交互

    public void FirstCheck(ItemName itemName)
    {
        for(int i = 0; i < interactives.Length; i++)
        {
            if (itemNames[i] == itemName)
            {
                interactives[i].EmptyClicked();
                EventHandler.CallItemUseEvent(itemName);
                break;
            }
        }
        for (int i = 0; i < interactives.Length; i++)
        {
            if (!interactives[i].isDone)
                return;
        }

        if(FinalNeedItem)
        {
            if(itemName == FinalNeed)
            {
                isDone = true;
                ClickAction();
            }
        }
        else
        {
            if (isFinal)
            {
                isDone = true;
                ClickAction();
            }
        }
        
        isFinal = true;
    }
    protected virtual void ClickAction()
    {
       
    }
}
