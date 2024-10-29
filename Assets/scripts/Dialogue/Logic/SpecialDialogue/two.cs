using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class two : DialogueManager
{
    public Animator animator;
    public oldwoman animatorcontroler;
    public littleboyrun littleboyrun;
    public override void OnstartAction()
    {
        gameObject.SetActive(true);
    }
    public override void OnEndAction()
    { 
            animator.SetBool("IsWalking", true);
            animatorcontroler.Back();
        littleboyrun.Back();
    }
}
