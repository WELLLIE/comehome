using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public void StartNewGame()
    {
        EventHandler.CallStartNweGameEvent(0);
    }

    public void ContuineGame()
    {

    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
