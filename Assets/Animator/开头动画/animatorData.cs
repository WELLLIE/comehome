using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animatorData : MonoBehaviour
{
    public Animator animator;
    public float time;
    public Transform thistransform;
    public Vector3 toposition;

    private void Start()
    {
        thistransform = GetComponent<Transform>();
        animator = GetComponent<Animator>();
        if(animator != null )
        animator.enabled = false;
    }
}
