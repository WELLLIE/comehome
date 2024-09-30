using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class seven : DialogueManager
{
    public GameObject back;
    public GameObject gameObjectfalse;
    public GameObject gameObjecttrue;
    public float timeblack;
    public endAside2 EndAside2;
    public override void OnEndAction()
    {
        back.SetActive(false);
        Invoke("beginEnd", timeblack);
        EventHandler.CallPassEvent(EventName.sleep);
    }

    private void beginEnd()
    {
        back.SetActive(true);
        gameObjectfalse.SetActive(false);
        gameObjecttrue.SetActive(true);
        EndAside2.aside2();
        EventHandler.CallPL(true);
    }
}
