using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fishbroth : MultipleInteractions
{
    public ItemName itemName;
    public GameObject Child;
    public GameObject gameObjectfalse;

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
        if (isDone)
        {
            Child.SetActive(false);
            gameObjectfalse.SetActive(false);
        }
        else
        {
            gameObjectfalse.SetActive(true);
        }
    }
    protected override void ClickAction()
    {
        InventoryManager.Instance.AddItemName(itemName);
        Child.SetActive(false);
        gameObjectfalse.SetActive(false);
    }
}
