using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameControler娱乐室1 : interactive
{
    private int fraction;
    private Text NumberText;
    private dart[] darts;
    public int index;
    public SceneName Game;
    public UnityEvent failEvent;
    public Sprite openSprite;
    public SpriteRenderer spriteRenderer;
    public GameObject Teleport;
    private void Awake()
    {
        index = 0;
        fraction = 0;
        darts = new dart[3];
        NumberText = GetComponentInChildren<Text>();
    }

    private void OnEnable()
    {
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
        EventHandler.MiniGameCheck += OnMiniGameCheck;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
        EventHandler.MiniGameCheck -= OnMiniGameCheck;
    }

    private void OnMiniGameCheck(int number,dart dart)
    {
        index++;
        fraction += number;
        NumberText.text = fraction.ToString();
        darts[index-1] = dart;
        if (index == 3)
        {
            if (fraction > 100)
            {
                spriteRenderer.sprite = openSprite;
                transform.GetChild(0).gameObject.SetActive(true);
                isDone = true;
                //var name = Game.ToString();
                EventHandler.CallGamePassEvent(Game);
                Teleport.gameObject.SetActive(true);
            }
            else
            {
                for(int i=0;i<3;i++)
                {
                    darts[i].isDone = false;
                }
                failEvent.Invoke();
            }
        }
     
    }

    private void OnAfterSceneLoadedEvent()
    {
        if (!isDone)
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
             spriteRenderer.sprite = openSprite;
        }
    }
}
