using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultipleInteractions2 : MonoBehaviour
{
    public interactive[] interactives;
    public ItemName needItem;
    public ItemName[] itemNames;
    public bool isDone;
    //需要与物品交互

    public void CheckItem(ItemName itemName)
    {
        for (int i = 0; i < interactives.Length; i++)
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

        if(itemName == needItem)
        OnClickAction();
    }

    public void EmptyClicked()
    {
        
    }

    protected virtual void OnClickAction()
    {

    }
}
