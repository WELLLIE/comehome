using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class littleboyrun : MonoBehaviour
{
    public float time;
    public Tweener twe;
    public Tweener twe2;
    public Vector3 myposition;
    public Vector3 youposition;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        animator = GetComponent<Animator>();

        twe = transform.DOMove(myposition, time).SetEase(Ease.Linear).OnComplete(OnMoveComplete);
        twe.Pause();
        twe.SetAutoKill(false);

        twe2 = transform.DOMove(youposition, time).SetEase(Ease.Linear).OnComplete(OnMoveComplete2);//到底该怎么使用DoTween呢
        twe2.Pause();
        twe2.SetAutoKill(false);



    }
    private void OnMoveComplete()
    {

        //animator.SetBool("IsWalking", false);

        spriteRenderer.flipX = true;

    }

    public void Forward()
    {
        twe.PlayForward();
    }
    public void Back()
    {
        twe2.PlayForward();
    }

    private void OnMoveComplete2()
    {

    }
}
