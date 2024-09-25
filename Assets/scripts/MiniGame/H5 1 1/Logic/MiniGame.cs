using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MiniGame : MonoBehaviour
{
    public UnityEvent OnGameFinish;

    public SceneName gameName;

    public SpriteRenderer spriteRenderer;

    public Sprite sprite;

    public bool isFinish;

    public void onUpdateGameState()
    {
        if (isFinish)
        {
            GetComponent<Collider2D>().enabled = false;
            spriteRenderer.sprite = sprite;
            OnGameFinish?.Invoke();
        }
    }

}
