using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enddoor : interactive
{
    public GameObject gameObjecttrue;
    public GameObject gameObjecttrue2;
    public GameObject gameObjecttrue3;

    protected override void OnClickedAction()
    {
        TransitionManager.Instance.SameSceneaTransition(gameObjecttrue);
        Invoke("next", 1f);
    }

    private void next()
    {
        TransitionManager.Instance.SameSceneaTransition(gameObjecttrue2);
        Invoke("next2", 1f);
    }
    private void next2()
    {
        gameObjecttrue3.SetActive(true);
    }
 }

