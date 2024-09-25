using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class five : DialogueManager
{
    public GameObject startgameObjecttrue;
    //    public GameObject startgameObjectfalse;
    public GameObject endgameObjecttrue;
    public GameObject endgameObjecttrue2;
    public GameObject endgameObjectfalse;
    public EventName eventName;
    public override void OnstartAction()
    {
        //        startgameObjectfalse.SetActive(false);
        startgameObjecttrue.SetActive(true);
    }
    public override void OnEndAction()
    {
        EventHandler.CallPassEvent(eventName);
        endgameObjectfalse.SetActive(false);
        endgameObjecttrue.SetActive(true);
        endgameObjecttrue2.SetActive(true);
    }
}
