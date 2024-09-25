using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class interactive : MonoBehaviour
{
    public bool isDone;
    public ItemName requireItem;
     
    public virtual void CheckItem(ItemName itemName)
    {
        if(itemName == requireItem && !isDone && requireItem != ItemName.none) 
        {

            //使用物品，移除物品
            EventHandler.CallItemUseEvent(itemName);
            OnClickedAction();

            isDone = true;
            
        }
        else if(requireItem == ItemName.none)
        {
            

            OnClickedAction();
            isDone = true;
        }//这是多余的
    }
    //默认是正确的物品时候执行
    protected virtual void OnClickedAction() 
    {
        
            
    }

    public virtual void EmptyClicked()
    {
        if (requireItem == ItemName.none)
        {
            isDone = true;

            OnClickedAction();
        }
        else
        {
            Debug.Log("空点");
        }
    }
}
