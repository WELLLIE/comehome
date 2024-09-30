using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeControler : MonoBehaviour
{
    [Header("³¡¾°µÄÇÐ»»")]
    public SceneName SceneNamefrom;
    public SceneName SceneNameto;
    [Header("ÇÐ»»µÄ±³¾°")]
    public GameObject[] backgrounds;
    [Header("±³¾°ÇÐ»»µÄÊ±¼ä")]
    public float Time1;
    public float Time2;
    public float Time3;
    public float Time4;
    public float Time5;
    private void Start()
    {
        Invoke("first", Time1);
    }
    private void first()
    {
        TransitionManager.Instance.OnSameSceneaTransition(backgrounds[1]);
        backgrounds[0].gameObject.SetActive(false);
        Invoke("second", Time2);
    }

    private void second()
    {
        TransitionManager.Instance.OnSameSceneaTransition(backgrounds[2]);
        backgrounds[1].gameObject.SetActive(false);
        Invoke("third", Time3);
    }
    private void third() 
    {
        TransitionManager.Instance.OnSameSceneaTransition(backgrounds[3]);
        backgrounds[2].gameObject.SetActive(false);
        Invoke("forth", Time4);
    }

    private void forth()
    {
        TransitionManager.Instance.OnSameSceneaTransition(backgrounds[4]);
        backgrounds[3].gameObject.SetActive(false);
        Invoke("End", Time5);
    }

    private void End() 
    {
        TransitionManager.Instance.Transition(SceneNamefrom,SceneNameto);
    }
}

