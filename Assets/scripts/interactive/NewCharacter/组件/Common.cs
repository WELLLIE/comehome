using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Common : Character
{
    GameObject Child;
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
        
    }
    protected override void OnClickedAction()
    {
        Child.SetActive(true);
        this.gameObject.SetActive(false);
    }
}
