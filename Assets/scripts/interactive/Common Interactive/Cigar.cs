using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cigar : interactive
{
    // Start is called before the first frame update
    public GameObject gameObject1;
    public GameObject gameObject2;
    public GameObject[] gameObjects;
    public GameObject[] gameObjects2;
    private BoxCollider2D coll;
    private void Awake()
    {
        coll = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
    }
    private void OnAfterSceneLoadedEvent()
    {
        if (!isDone)
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            for (int i = 0; i < gameObjects.Length; i++)
            {
                gameObjects[i].SetActive(false);
                gameObjects2[i].SetActive(true);
            }
            coll.enabled = false;
        }
    }
    protected override void OnClickedAction()
    {
        if(!gameObject1.activeSelf)
        {
            for (int i = 0; i < gameObjects.Length; i++)
            {
                gameObjects[i].SetActive(false);
                gameObjects2[i].SetActive(true);
            }

            transform.GetChild(0).gameObject.SetActive(true);
            coll.enabled = false;
        }
        else
        {
            isDone = false;
        }
    }
}
