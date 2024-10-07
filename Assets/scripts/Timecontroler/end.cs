using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class end : MonoBehaviour
{
    public GameObject gameobjectfalse;
    public SceneName sceneNamefrom;
    public SceneName sceneNameto;
    public float Time;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("End", Time);
    }

    private void End()
    {
        gameobjectfalse.SetActive(false);
        Invoke("End2", Time);
        
    }

    private void End2()
    {
        TransitionManager.Instance.Transition(sceneNamefrom, sceneNameto);
        EventHandler.CallPL(false);
    }
}
