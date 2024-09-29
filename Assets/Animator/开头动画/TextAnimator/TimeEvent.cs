using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeEvent : MonoBehaviour
{
    public TextAnimator textAnimator;
    public animatorManager manager;
    public GameObject gameObjectfalse;
    public float timesit;
    public float timetext;
    public float timestop;

    void Start()
    {
        Invoke("CallMethod", timesit); // 2 秒后调用 CallMethod
    }

    void CallMethod()
    {
        //开始对话
        textAnimator.Text();
        Invoke("CallMethod2", timetext);
    }
    void CallMethod2()
    {
        //人物站起来
        gameObjectfalse.SetActive(false);
        Invoke("CallMethod3", timestop);
    }
    void CallMethod3()
    {
        //开始走路
        manager.BeginAnimator();
    }
}
