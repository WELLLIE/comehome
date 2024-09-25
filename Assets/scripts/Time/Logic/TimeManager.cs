using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public int TimeNumber;

    public TimeToolUI timeToolUI;

    public void Awake()
    {
        TimeNumber = 0;
        timeToolUI.updateTimeText(TimeNumber);
    }

    private void OnEnable()
    {
        EventHandler.TimeChange += OnTimeChange;
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
    }

    private void OnDisable()
    {
        EventHandler.TimeChange -= OnTimeChange;
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
    }

    private void OnAfterSceneLoadedEvent()
    {
        EventHandler.CallNowTime(TimeNumber);
    }

    //是不是可以使用一个循环，如果他是none，则可以开始更新
    private void OnTimeChange()
    {
        TimeNumber++;
        timeToolUI.updateTimeText(TimeNumber);
    }
}
