using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour
{
    public int MusicNumber;
    void Start()
    {
        EventHandler.CallMusicChange(MusicNumber);
    }
}
