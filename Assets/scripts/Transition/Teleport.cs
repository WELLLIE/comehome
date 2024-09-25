using System.Collections;
using System.Collections.Generic;
using System.Transactions;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public SceneName sceneFrom;

    public SceneName sceneToGo;

    public void TeleportToScence()
    {
        TransitionManager.Instance.Transition(sceneFrom, sceneToGo);
    }
}
