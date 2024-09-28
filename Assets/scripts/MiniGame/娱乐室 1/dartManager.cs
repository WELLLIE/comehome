using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dartManager : MonoBehaviour
{

    public GameObject[] darts;
    void Start()
    {
        for(int i = 0;i < 3;i++)
        {
            darts[i].SetActive(true);
        }
        
    }
}
