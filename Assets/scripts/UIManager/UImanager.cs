using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UImanager : MonoBehaviour
{
    public GameObject Button;

    private void OnEnable()
    {
        EventHandler.StartNewGameEvent += OnstarNewGameEvent;
    }

    private void OnDisable()
    {
        EventHandler.StartNewGameEvent += OnstarNewGameEvent;
    }

    private void OnstarNewGameEvent(int obj)
    {
        Button.gameObject.SetActive(true);
    }
}
