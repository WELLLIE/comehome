using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class end2 : MonoBehaviour
{
    public GameObject gameobjecttrue;
    [Header("等待主角说话的时间")]
    public float Time1;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("End", Time1);
    }
    private void End()
    {
        gameobjecttrue.SetActive(true);
    }
}
