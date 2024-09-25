using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeToolScene : MonoBehaviour
{
    private void OnEnable()
    {
        EventHandler.NowTime += OnNowTime; 
    }
    private void OnDisable()
    {
        EventHandler.NowTime += OnNowTime;
    }

    private void OnNowTime(int number)
    {
        
    }
}
