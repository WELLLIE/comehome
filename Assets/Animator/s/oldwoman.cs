using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class oldwoman : MonoBehaviour
{
    public float time;
    public Tweener twe;
    public Tweener twe2;
    public Vector3 myposition;
    public Vector3 youposition;
    private Animator animator;
    public GameObject gameObjectappear;
    public DialogueManager dialogueManager;
    public string[] dialogueSentences;
    public string[] names;
    private SpriteRenderer spriteRenderer;
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        animator = GetComponent<Animator>();

        twe = transform.DOMove(myposition, 3).SetEase(Ease.Linear).OnComplete(OnMoveComplete);
        twe.Pause();
        twe.SetAutoKill(false);

        twe2 = transform.DOMove(youposition, 3).SetEase(Ease.Linear).OnComplete(OnMoveComplete2);//到底该怎么使用DoTween呢
        twe2.Pause();
        twe2.SetAutoKill(false);

        

    }
    private void OnMoveComplete()
    {

        animator.SetBool("IsWalking", false);

        dialogueManager.StartDialogue(dialogueSentences,names);//

        gameObjectappear.SetActive(true);

        spriteRenderer.flipX = true;

        EventHandler.CallGameStateChangeEvent(GameState.GamePlay);

    }

    public void Forward()
    {
        twe.PlayForward();
        EventHandler.CallGameStateChangeEvent(GameState.Pause);
    }
    public void Back()
    {
        twe2.PlayForward();
        EventHandler.CallGameStateChangeEvent(GameState.Pause);
    }

    private void OnMoveComplete2()
    {
        EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
    }
}

