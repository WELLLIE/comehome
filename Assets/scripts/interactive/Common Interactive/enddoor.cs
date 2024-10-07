using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enddoor : interactive
{
    public float time;
    public GameObject gameObjecttrue;
    public GameObject gameObjecttrue2;
    public GameObject gameObjecttrue3;
    public GameObject gameObjecttrue4;
    private BoxCollider2D boxCollider2;

    private void Start()
    {
        boxCollider2 = GetComponent<BoxCollider2D>();
    }

    protected override void OnClickedAction()
    {
        boxCollider2.enabled = false;
        TransitionManager.Instance.OnSameSceneaTransition(gameObjecttrue);

        Invoke("next", time);
    }

    private void next()
    {

        TransitionManager.Instance.OnSameSceneaTransition(gameObjecttrue2);

        Invoke("next2", time);
    }
    private void next2()
    {
        gameObjecttrue3.SetActive(true);
        gameObjecttrue4.SetActive(true);
    }
 }

