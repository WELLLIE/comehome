using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class casinotable : MultipleInteractions
{
    private Collider2D mycollider2D;
    public GameObject gameObjecttrue;
    public GameObject gameObjectfalse2;
    public GameObject gameObjecttrue2;

    private void Start()
    {
        mycollider2D = GetComponent<Collider2D>();
        if(isDone)
        {
            gameObjecttrue.SetActive(true);
            gameObjecttrue2.SetActive(true);
            gameObjectfalse2.SetActive(false);
            mycollider2D.enabled = false;
        }
        else
        {
            gameObjecttrue.SetActive(false);
        }
    }
    protected override void ClickAction()
    {
        gameObjecttrue.SetActive(true);
        gameObjecttrue2.SetActive(true);
        gameObjectfalse2.SetActive(false);
        mycollider2D.enabled = false;
    }
}
