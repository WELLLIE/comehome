using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniGame1Controler : MonoBehaviour
{
    public List<ButtonControler> ButtonList;

    public List<int> orderList = new List<int>();

    private int[] TrueOrder = { 1, 2, 4, 3 };

    private bool orderIstrue;

    public void AddNumber(int number)
    {
        orderList.Add(number);
        checkOrder();
    }

    private void checkOrder()
    {
        if(orderList.Count < 4)
        {
            return;
        }

        orderIstrue = true;
        for(int i = 0; i < orderList.Count; i++)
        {
            if (orderList[i] != TrueOrder[i])
            {
                orderIstrue = false;
                break;
            }
        }

        if(orderIstrue)
        {
            isTrueAction();
        }

        for(int i = 0;i < orderList.Count; i++)
        {
            ButtonList[i].isSelected = false;
            ButtonList[i].gameObject.SetActive(true);
        }

        orderList.Clear();
    }
    private void isTrueAction()
    {
        Debug.Log("right");
    }
}


