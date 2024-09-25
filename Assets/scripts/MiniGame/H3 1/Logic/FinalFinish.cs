using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalFinish : MonoBehaviour
{
    public ItemName itemName;

    public SceneName sceneFrom;

    public SceneName sceneToGo;

    public void Finish()
    {
        InventoryManager.Instance.AddItemName(itemName);
        TransitionManager.Instance.Transition(sceneFrom, sceneToGo);
    }
}
