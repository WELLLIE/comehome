using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class four : DialogueManager
{
    public GameObject startgameObjecttrue;
//    public GameObject startgameObjectfalse;
    public GameObject endgameObjecttrue;
    public GameObject endgameObjectfalse;

    public override void OnstartAction()
    {
//        startgameObjectfalse.SetActive(false);
        startgameObjecttrue.SetActive(true);
    }
    public override void OnEndAction()
    {
        endgameObjectfalse.SetActive(false);
        endgameObjecttrue.SetActive(true);
    }

    
}
