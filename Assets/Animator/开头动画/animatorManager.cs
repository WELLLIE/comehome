using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using UnityEngine.UIElements;
using System;
using UnityEngine.SocialPlatforms;

public class animatorManager : MonoBehaviour
{
    public animatorData protagonist;
    public animatorData background;
    public TextAnimator TextAnimator;
    private Tweener backtwe;
    private Tweener backtwe2;
    private Tweener protwe;

    public float time;
    public float timeblack;
    public GameObject gameObjectfalse;
    public Vector3 position2;

    public SceneName sceneFrom;

    public SceneName sceneToGo;


    private void Start()
    {
        backtwe = background.transform.DOMove(background.toposition, background.time).SetEase(Ease.Linear).OnComplete(backcomplete);
        backtwe.Pause();
        backtwe.SetAutoKill(false);
        backtwe2 = background.transform.DOMove(position2, time).SetEase(Ease.Linear).OnComplete(backcomplete2);
        backtwe2.Pause();
        backtwe2.SetAutoKill(false);
        protwe = protagonist.transform.DOMove(protagonist.toposition, protagonist.time).SetEase(Ease.Linear).OnComplete(CompleteAction);
        protwe.Pause();
        protwe.SetAutoKill(false);
    }
    void Update()
    {
        // 检测用户是否按下 Esc 键
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CompleteAction();
        }
    }
    public void BeginAnimator()
    {
        backtwe.PlayForward();
        protagonist.animator.enabled = true;
    }
    private void backcomplete()
    {
        //第二次对话
        backtwe2.PlayForward();
        TextAnimator.Text2();
    }

    private void backcomplete2()
    {
        //第三次对话，并且改变。。。。
        protwe.PlayForward();
        TextAnimator.Text3();
    }

    private void CompleteAction()
    {
        gameObjectfalse.SetActive(false);
        Invoke("CallMethod", timeblack);      
    }

    void CallMethod()
    {
        TransitionManager.Instance.Transition(sceneFrom, sceneToGo);
    }
}
