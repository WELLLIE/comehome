using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hook2 : MonoBehaviour
{
    public float time;
    public Vector3 position;
    public Vector3 position2;
    public Vector3 position3;
    public Vector3 position4;
    public Vector3 position5;
    public Vector3 position6;
    public Vector3 position7;
    public Vector3 position8;
    public Vector3 position9;
    //private Animator myanimator;
    private SpriteRenderer spriteRenderer;
    public Tweener twe;
    public Tweener twe2;
    public Tweener twe3;
    public Tweener twe4;
    public Tweener twe5;
    public Tweener twe6;
    public Tweener twe7;
    public Tweener twe8;
    public Tweener twe9;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        //    myanimator  = GetComponent<Animator>();
        twe = transform.DOMove(position, 1).SetEase(Ease.Linear).OnComplete(twe2.PlayForward);
        twe.Pause();
        twe.SetAutoKill(false);
        twe2 = transform.DOMove(position2, 1).SetEase(Ease.Linear).OnComplete(twe3.PlayForward);//到底该怎么使用DoTween呢
        twe2.Pause();
        twe2.SetAutoKill(false);
        twe3 = transform.DOMove(position3, 1).SetEase(Ease.Linear).OnComplete(twe4.PlayForward);
        twe3.Pause();
        twe3.SetAutoKill(false);
        twe4 = transform.DOMove(position4, 1).SetEase(Ease.Linear).OnComplete(twe5.PlayForward);
        twe4.Pause();
        twe4.SetAutoKill(false);
        twe5 = transform.DOMove(position5, 1).SetEase(Ease.Linear).OnComplete(twe6.PlayForward);
        twe5.Pause();
        twe5.SetAutoKill(false);
        twe6 = transform.DOMove(position6, 1).SetEase(Ease.Linear).OnComplete(twe7.PlayForward);
        twe6.Pause();
        twe6.SetAutoKill(false);
        twe7 = transform.DOMove(position7, 1).SetEase(Ease.Linear).OnComplete(twe8.PlayForward);
        twe7.Pause();
        twe7.SetAutoKill(false);
        twe8 = transform.DOMove(position8, 1).SetEase(Ease.Linear).OnComplete(twe9.PlayForward);
        twe8.Pause();
        twe8.SetAutoKill(false);
        twe9 = transform.DOMove(position9, 1).SetEase(Ease.Linear).OnComplete(OnMoveComplete);
        twe9.Pause();
        twe9.SetAutoKill(false);
    }

    public void Forward()
    {
        twe.PlayForward();
    }
    private void OnMoveComplete()
    {
        
    }
}
