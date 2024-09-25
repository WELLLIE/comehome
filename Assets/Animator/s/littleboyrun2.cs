using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class littleboyrun2 : MonoBehaviour
{
    public float time;
    public Vector3 myposition;
    //private Animator myanimator;
    private SpriteRenderer spriteRenderer;
    public Tweener twe;
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

    //    myanimator  = GetComponent<Animator>();

        twe = transform.DOMove(myposition, time).SetEase(Ease.Linear);
    }
}
