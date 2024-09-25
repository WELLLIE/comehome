using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonControler : MonoBehaviour
{

    public bool isSelected;

    public MiniGame1Controler GameControlerH5;

    public void OnButtonClick(int number)
    {
        if (!isSelected)
        {   
            isSelected = true;
            this.gameObject.SetActive(false);
            GameControlerH5.AddNumber(number);
        }
    }
}
