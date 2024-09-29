using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MiniGameControler娱乐室22 : MonoBehaviour
{
    public UnityEvent OnFinish;
    public SceneName gameName;

    public int[] PassWord;
    private int[] MyPassWord;
    void Start()
    {
        MyPassWord = new int[PassWord.Length];
        for (int i = 0; i < PassWord.Length; i++)
        {
            MyPassWord[i] = 0;
        }
    }

    private void OnEnable()
    {
        EventHandler.CheckPassWord += OnCheckPassword;
    }
    private void OnDisable()
    {
        EventHandler.CheckPassWord -= OnCheckPassword;
    }

    private void OnCheckPassword(int x, int number)
    {
        MyPassWord[x] = number;

        for (int i = 0; i < PassWord.Length; i++)
        {
            if (MyPassWord[i] != PassWord[i])
                return;
        }
        //string gamename = gameName.ToString();
        EventHandler.CallGamePassEvent(gameName);
        OnFinish?.Invoke();
    }
}
