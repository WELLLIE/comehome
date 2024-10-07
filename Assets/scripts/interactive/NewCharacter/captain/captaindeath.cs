using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class captaindeath : interactive
{
    [Header("场景切换")]
    public SceneName SceneNamefrom;
    public SceneName SceneNameto;
    [Header("场景的人物变化")]
    public GameObject gameObjectfalse;
    public GameObject gameObjecttrue;
    private void OnEnable()
    {
        //注册处理程序
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
    }

    private void OnAfterSceneLoadedEvent()
    {
        if(isDone)
        {
            gameObjectfalse.SetActive(false);
            gameObjecttrue.SetActive(true);
        }
    }

    protected override void OnClickedAction()
    {
        isDone = true;
        TransitionManager.Instance.Transition(SceneNamefrom, SceneNameto);
    }
}
