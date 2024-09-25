using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class circuitPrefab : MonoBehaviour
{
    public bool isinstall;
    public SpriteRenderer spriteRender;

    public Sprite isinstallsprite;
    public Sprite UnBrightsprite;
    public Sprite Brightsprite;
    public int i;
    public int j;

    private void Awake()
    {
        spriteRender = GetComponent<SpriteRenderer>();
        spriteRender.sprite = UnBrightsprite;
    }
    public void OnPointerClick()
    {
       if(!isinstall)
        {
            isinstall = true;
            spriteRender.sprite = isinstallsprite;
            EventHandler.CallUpdateMaze(i,j);

        }
        else
        {
            isinstall = false;
            spriteRender.sprite = UnBrightsprite;
            EventHandler.CallUpdateMaze(i,j);
        }
    }

    public void  bright()
    {
        if(!isinstall)
        {
            spriteRender.sprite = Brightsprite;
        }
    }

    public void Unbright()
    {
        if (!isinstall)
        {
            spriteRender.sprite = UnBrightsprite;
        }
    }
}
